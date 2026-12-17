using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using SmartTaskAI.API.Configurations;
using SmartTaskAI.API.Data;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Middleware;
using SmartTaskAI.API.Repositories;
using SmartTaskAI.API.Services;

var builder = WebApplication.CreateBuilder(args);

LoadDotEnv(Path.Combine(builder.Environment.ContentRootPath, ".env"));
builder.Configuration.AddEnvironmentVariables();

var environmentOverrides = new Dictionary<string, string?>();

AddEnvironmentOverride(
    environmentOverrides,
    "MONGODB_CONNECTION_STRING",
    $"{MongoDbSettings.SectionName}:ConnectionString");
AddEnvironmentOverride(
    environmentOverrides,
    "JWT_SECRET_KEY",
    $"{JwtSettings.SectionName}:SecretKey");
AddEnvironmentOverride(
    environmentOverrides,
    "OPENAI_API_KEY",
    $"{OpenAISettings.SectionName}:ApiKey");
AddEnvironmentOverride(environmentOverrides, "SMTP_HOST", $"{EmailSettings.SectionName}:SmtpHost");
AddEnvironmentOverride(environmentOverrides, "SMTP_PORT", $"{EmailSettings.SectionName}:SmtpPort");
AddEnvironmentOverride(environmentOverrides, "SMTP_USERNAME", $"{EmailSettings.SectionName}:SmtpUsername");
AddEnvironmentOverride(environmentOverrides, "SMTP_PASSWORD", $"{EmailSettings.SectionName}:SmtpPassword");
AddEnvironmentOverride(environmentOverrides, "SMTP_FROM_EMAIL", $"{EmailSettings.SectionName}:FromEmail");

builder.Configuration.AddInMemoryCollection(environmentOverrides);

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<OpenAISettings>(
    builder.Configuration.GetSection(OpenAISettings.SectionName));
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection(EmailSettings.SectionName));

var mongoDbSettings = builder.Configuration
    .GetSection(MongoDbSettings.SectionName)
    .Get<MongoDbSettings>() ?? new MongoDbSettings();

ValidateRequiredSetting(
    mongoDbSettings.ConnectionString,
    "MONGODB_CONNECTION_STRING",
    "MongoDb:ConnectionString");

builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(mongoDbSettings.ConnectionString));
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddHostedService<MongoDbIndexInitializer>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IRevokedTokenRepository, RevokedTokenRepository>();
builder.Services.AddScoped<IEmailReminderRepository, EmailReminderRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddHostedService<EmailReminderWorker>();
builder.Services.AddHttpClient<IOpenAIClient, OpenAIClient>(client =>
{
    client.BaseAddress = new Uri("https://api.openai.com/v1/");
});
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Frontend",
        policy =>
        {
            policy.WithOrigins(
                    "http://localhost:5173",
                    "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var jwtSettings = builder.Configuration
    .GetSection(JwtSettings.SectionName)
    .Get<JwtSettings>() ?? new JwtSettings();

ValidateRequiredSetting(
    jwtSettings.SecretKey,
    "JWT_SECRET_KEY",
    "Jwt:SecretKey");

if (Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < 32)
{
    throw new InvalidOperationException("JWT_SECRET_KEY must be at least 32 bytes for HMAC SHA-256 signing.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            ClockSkew = TimeSpan.Zero,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers(options =>
{
    options.Filters.Add(new AuthorizeFilter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        JwtBearerDefaults.AuthenticationScheme,
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "Enter a JWT bearer token.",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = JwtBearerDefaults.AuthenticationScheme,
            BearerFormat = "JWT"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = JwtBearerDefaults.AuthenticationScheme
                    }
                },
                Array.Empty<string>()
            }
        });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");
app.UseAuthentication();
app.UseMiddleware<JwtRevocationMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();

static void AddEnvironmentOverride(
    IDictionary<string, string?> overrides,
    string environmentVariableName,
    string configurationKey)
{
    var value = Environment.GetEnvironmentVariable(environmentVariableName);

    if (!string.IsNullOrWhiteSpace(value))
    {
        overrides[configurationKey] = value;
    }
}

static void ValidateRequiredSetting(string value, string environmentVariableName, string configurationKey)
{
    if (string.IsNullOrWhiteSpace(value) ||
        value.Equals($"%{environmentVariableName}%", StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException(
            $"{configurationKey} is required. Set the {environmentVariableName} environment variable.");
    }
}

static void LoadDotEnv(string path)
{
    if (!File.Exists(path))
    {
        return;
    }

    foreach (var line in File.ReadLines(path))
    {
        var trimmedLine = line.Trim();

        if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith('#'))
        {
            continue;
        }

        var separatorIndex = trimmedLine.IndexOf('=');

        if (separatorIndex <= 0)
        {
            continue;
        }

        var key = trimmedLine[..separatorIndex].Trim();
        var value = trimmedLine[(separatorIndex + 1)..].Trim().Trim('"');

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
        {
            Environment.SetEnvironmentVariable(key, value);
        }
    }
}
