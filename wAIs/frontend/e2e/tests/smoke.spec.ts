import { expect, test } from '@playwright/test';

test('home page renders WAIs header', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByText('WAIs')).toBeVisible();
});
