# Kampüs Mağaza — Playwright Canlı Demo Rehberi

Sunumun **Slayt 12 (Canlı Demo)** kısmına geldiğinde aşağıdaki 3 adımı sırayla çalıştırman yeterli!

---

## Hazırlık (Sunumdan Önce 1 Kez Açabilirsin)
1. **Terminal 1 — MVC Uygulamasını Başlat:**
   ```powershell
   cd "c:\Users\Samet\Desktop\Yazılım Kalitesi\KampusMagazaDemo\KampusMagaza.Web"
   dotnet run
   ```
   Tarayıcıda `http://localhost:5050` adresinden **Kampüs Mağaza** uygulamasını hocaya 20 saniye gösterebilirsin (Giriş: `ogrenci@kampus.edu.tr` / `123456`).

2. **Terminal 2 — Test Klasörüne Gir:**
   ```powershell
   cd "c:\Users\Samet\Desktop\Yazılım Kalitesi\KampusMagazaDemo\playwright-tests"
   ```

---

## Canlı Demoda Göstereceğin 3 Adım (~5 dk)

### Adım 1: Codegen ile Kod Yazmadan Test Kaydetme (~1.5 dk)
```powershell
npx playwright codegen http://localhost:5050
```
- Açılan tarayıcıda bir ürün ara, sepete ekle veya giriş yap.
- Sağdaki pencerede Playwright'ın anlık olarak nasıl test kodu ürettiğini göster, sonra kapat.

### Adım 2: UI Mode ile 6 Testi Canlı İzleme (~2 dk)
```powershell
npx playwright test --ui
```
- Sol üstteki **▶ (Run all)** butonuna bas.
- 6 testin saniyeler içinde yeşile döndüğünü göster.
- Herhangi bir teste (örneğin `5. Sepete ürün ekleme`) tıkla ve zaman çizelgesinde fareyle gezinerek her adımın canlı ekran görüntüsünü göster!

### Adım 3: Terminalden Koşup HTML Raporunu Açma (~1.5 dk)
```powershell
npx playwright test
npx playwright show-report
```
- Tarayıcıda açılan şık HTML raporunda tüm test sürelerini ve adım adım Trace kaydını göster.

*(Not: Uygulamayı kapatmayı unutursan bile sorun değil; `playwright.config.ts` içindeki `webServer` ayarı sayesinde `npx playwright test` MVC uygulamasını kendisi otomatik başlatır!)*
