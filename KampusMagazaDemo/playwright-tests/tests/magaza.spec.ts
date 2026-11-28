import { test, expect } from '@playwright/test';

test.describe('Kampüs Mağaza - Uçtan Uca (E2E) Testler', () => {

  test('1. Ana sayfa açılıyor ve 6 ürün listeleniyor', async ({ page }) => {
    await page.goto('/');

    // Sayfa başlığı ve ana başlık kontrolü
    await expect(page).toHaveTitle(/Kampüs Mağaza/);
    await expect(page.getByRole('heading', { name: 'Kampüs Mağaza' })).toBeVisible();

    // 6 ürün kartının listelendiğini doğrula
    const products = page.getByTestId('product-card');
    await expect(products).toHaveCount(6);
  });

  test('2. Ürün arama ve kategori filtreleme çalışıyor', async ({ page }) => {
    await page.goto('/');

    // "Klavye" araması yap
    await page.getByPlaceholder('Ürün ara').fill('Klavye');
    await page.getByRole('button', { name: 'Ara' }).click();

    await expect(page.getByTestId('product-card')).toHaveCount(1);
    await expect(page.getByText('Mekanik Klavye')).toBeVisible();

    // Filtreyi temizleyip "Aksesuar" kategorisine tıkla
    await page.getByRole('link', { name: 'Temizle' }).click();
    await page.getByRole('link', { name: 'Aksesuar' }).click();

    await expect(page.getByTestId('product-card')).toHaveCount(2);
    await expect(page.getByText('Laptop Sırt Çantası')).toBeVisible();
    await expect(page.getByText('Çelik Termos Bardak')).toBeVisible();
  });

  test('3. Yanlış şifre ile giriş yapınca hata mesajı görünüyor', async ({ page }) => {
    await page.goto('/Account/Login');

    await page.getByLabel('E-posta').fill('ogrenci@kampus.edu.tr');
    await page.getByLabel('Şifre').fill('yanlis-sifre');
    await page.getByRole('button', { name: 'Giriş Yap' }).click();

    await expect(page.getByTestId('login-error')).toBeVisible();
    await expect(page.getByTestId('login-error')).toHaveText('E-posta veya şifre hatalı!');
  });

  test('4. Doğru bilgilerle giriş yapılıp çıkış yapılabiliyor', async ({ page }) => {
    await page.goto('/Account/Login');

    await page.getByLabel('E-posta').fill('ogrenci@kampus.edu.tr');
    await page.getByLabel('Şifre').fill('123456');
    await page.getByRole('button', { name: 'Giriş Yap' }).click();

    // Ana sayfaya yönlendiğini ve kullanıcı adının göründüğünü doğrula
    await expect(page).toHaveURL('/');
    await expect(page.getByTestId('user-greeting')).toHaveText('Merhaba, Samet');

    // Çıkış yap
    await page.getByRole('button', { name: 'Çıkış Yap' }).click();
    await expect(page.getByRole('link', { name: 'Giriş Yap' })).toBeVisible();
  });

  test('5. Sepete ürün ekleme, adet artırma ve toplam fiyat kontrolü', async ({ page }) => {
    await page.goto('/');

    // Kablosuz Kulaklık (1.250 TL) ve Termos Bardak (350 TL) ekle
    await page.getByRole('button', { name: 'Kablosuz Kulaklık Sepete Ekle' }).click();
    await expect(page.getByTestId('cart-count')).toHaveText('1');

    await page.getByRole('button', { name: 'Çelik Termos Bardak Sepete Ekle' }).click();
    await expect(page.getByTestId('cart-count')).toHaveText('2');

    // Sepete git ve toplam tutarı kontrol et (1.250 + 350 = 1.600 TL)
    await page.getByTestId('cart-link').click();
    await expect(page.getByTestId('cart-total')).toContainText('1.600');

    // Termos adetini +1 artır (1.250 + 700 = 1.950 TL)
    await page.getByRole('button', { name: 'Çelik Termos Bardak artır' }).click();
    await expect(page.getByTestId('cart-total')).toContainText('1.950');
  });

  test('6. Eksik form doğrulaması ve uçtan uca sipariş tamamlama', async ({ page }) => {
    await page.goto('/');

    // Sepete Not Defteri Seti (180 TL) ekle ve sepete git
    await page.getByRole('button', { name: 'Not Defteri Seti Sepete Ekle' }).click();
    await page.getByTestId('cart-link').click();

    // Formu boş gönderince doğrulama uyarısı çıkmalı
    await page.getByRole('button', { name: 'Siparişi Onayla' }).click();
    await expect(page.getByTestId('checkout-error')).toBeVisible();

    // Bilgileri doldurup siparişi onayla
    await page.getByLabel('Ad Soyad').fill('Samet Yılmaz');
    await page.getByLabel('Teslimat Adresi').fill('Mühendislik Fakültesi B Blok');
    await page.getByRole('button', { name: 'Siparişi Onayla' }).click();

    // Onay ekranını ve sipariş numarasını doğrula
    await expect(page.getByTestId('order-success')).toBeVisible();
    await expect(page.getByRole('heading', { name: 'Siparişiniz Alındı!' })).toBeVisible();
    await expect(page.getByTestId('order-number')).toContainText('KM-2026-');
    await expect(page.getByTestId('cart-count')).toHaveText('0');
  });

});
