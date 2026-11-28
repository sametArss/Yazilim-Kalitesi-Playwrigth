import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  retries: 0,
  reporter: [['html', { open: 'never' }], ['list']],

  use: {
    baseURL: 'http://localhost:5050',
    trace: 'on',
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
    locale: 'tr-TR',
  },

  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
  ],

  // MVC uygulaması açık değilse Playwright otomatik başlatır, açıksa mevcut olanı kullanır
  webServer: {
    command: 'dotnet run --project ../KampusMagaza.Web',
    url: 'http://localhost:5050',
    reuseExistingServer: true,
    timeout: 60000,
  },
});
