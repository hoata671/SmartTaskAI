import { expect, test } from '@playwright/test'

const uniqueEmail = () => `e2e.${Date.now()}.${Math.random().toString(16).slice(2)}@example.com`

async function registerAndLogin(page) {
  const email = uniqueEmail()

  await registerOnly(page, email)
  await page.getByRole('button', { name: 'Logout' }).click()
  await expect(page.getByRole('heading', { name: 'Login' })).toBeVisible()

  await page.getByLabel('Email').fill(email)
  await page.getByLabel('Password').fill('Password123!')
  await page.getByRole('button', { name: 'Login' }).click()
  await expect(page.getByRole('heading', { name: 'Overview' })).toBeVisible()
}

async function registerOnly(page, email = uniqueEmail()) {
  await page.goto('/register')
  await page.getByLabel('Full name').fill('E2E Tester')
  await page.getByLabel('Email').fill(email)
  await page.getByLabel('Password', { exact: true }).fill('Password123!')
  await page.getByLabel('Confirm password').fill('Password123!')
  await page.getByRole('button', { name: 'Create account' }).click()
  await expect(page.getByRole('heading', { name: 'Overview' })).toBeVisible()
}

async function createTask(page, title, priority = 'urgent') {
  await page.goto('/tasks')
  await page.getByLabel('Title').fill(title)
  await page.getByLabel('Description').fill(`Description for ${title}`)
  await page.getByLabel('Priority').selectOption(priority)
  await page.getByLabel('Deadline').fill('2026-05-24T10:30')
  await page.getByRole('button', { name: 'Create task' }).click()
  await expect(page.getByRole('heading', { name: title })).toBeVisible()
}

test.describe('SmartTask AI integrated frontend flows', () => {
  test('desktop flow covers auth, tasks, calendar, analytics, AI, and notifications', async ({ page }) => {
    test.setTimeout(120000)
    await page.setViewportSize({ width: 1440, height: 980 })
    await registerAndLogin(page)

    await createTask(page, 'E2E urgent task', 'urgent')

    await page.getByRole('button', { name: 'Edit task' }).first().click()
    await page.getByLabel('Title').fill('E2E urgent task updated')
    await page.getByRole('button', { name: 'Save changes' }).click()
    await expect(page.getByText('E2E urgent task updated')).toBeVisible()

    await page.getByLabel('Update task status').first().selectOption('completed')
    await expect(page.getByText('completed').first()).toBeVisible()

    await createTask(page, 'E2E AI reminder task', 'urgent')

    await page.goto('/calendar')
    await expect(page.getByRole('heading', { name: 'Calendar' })).toBeVisible()
    await expect(page.locator('.fc')).toBeVisible()
    await page.getByRole('button', { name: 'week' }).click()
    await expect(page.locator('.fc-timegrid')).toBeVisible()
    await page.getByRole('button', { name: 'day', exact: true }).click()
    await expect(page.locator('.fc-timegrid')).toBeVisible()

    await page.goto('/analytics')
    await expect(page.getByRole('heading', { name: 'Analytics' })).toBeVisible()
    await expect(page.getByText('Completion rate')).toBeVisible()
    await expect(page.getByText('Priority distribution')).toBeVisible()

    await page.goto('/ai')
    await expect(page.getByRole('heading', { name: 'AI Assistant' })).toBeVisible()
    await expect(page.getByText('Task recommendations')).toBeVisible()
    await page.getByRole('button', { name: 'Generate reminder' }).click()
    await expect(page.getByRole('button', { name: 'Generate reminder' })).toBeVisible({
      timeout: 60000,
    })

    await page.goto('/')
    await expect(page.getByText('Notifications')).toBeVisible()

    await page.goto('/tasks')
    page.on('dialog', (dialog) => dialog.accept())
    await page.getByRole('button', { name: 'Delete task' }).first().click()
  })

  test('mobile layout exposes navigation and dashboard content', async ({ page }) => {
    await page.setViewportSize({ width: 390, height: 844 })
    await registerOnly(page)
    await expect(page.getByRole('heading', { name: 'Overview' })).toBeVisible()
    await page.getByRole('button', { name: 'Open navigation' }).click()
    await expect(page.getByRole('link', { name: 'My Tasks' })).toBeVisible()
    await page.getByRole('link', { name: 'My Tasks' }).click()
    await expect(page.getByRole('heading', { name: 'My Tasks' })).toBeVisible()
  })
})
