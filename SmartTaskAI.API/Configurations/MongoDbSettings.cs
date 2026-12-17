namespace SmartTaskAI.API.Configurations;

public sealed class MongoDbSettings
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = "SmartTaskAI";

    public string UsersCollectionName { get; set; } = "Users";

    public string TasksCollectionName { get; set; } = "Tasks";

    public string NotificationsCollectionName { get; set; } = "Notifications";

    public string RevokedTokensCollectionName { get; set; } = "RevokedTokens";

    public string EmailRemindersCollectionName { get; set; } = "EmailReminders";
}
