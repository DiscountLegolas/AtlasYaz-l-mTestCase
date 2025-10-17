# AtlasYazılım TestCase — Backend + SPA (Vite + React)

Visual Studio tarafından oluşturulmuş küçük bir örnek çözüm. İçeriğinde şunlar bulunur:

* **`TestCase.Server`** — ASP.NET Core Web API (.NET 8) projesi. EF Core (SQLite in-memory), Polly politikaları, middleware ve Swagger içerir.
* **`testcase.client`** — React + Vite SPA (Single Page Application) ön yüzü. HTTPS destekli geliştirme sunucusu ve SPA proxy ayarları mevcuttur.
* (Ayrıca şablonla oluşturulmuş küçük bir **`API`** örnek projesi de dahildir.)

Bu README dosyası, çözümün nasıl çalıştırılacağını, önemli uç noktaların (endpoint) nerede olduğunu ve kısa örnekleri açıklar.

---

## Gereksinimler

* .NET 8 SDK
* Node.js (v18+ önerilir) ve npm
* Visual Studio 2022 (önerilen) veya VS Code + CLI
* Docker (isteğe bağlı, konteyner olarak çalıştırmak için)

---

## Proje yapısı (önemli dizinler)

* **`TestCase\TestCase.Server`** — Sunucu projesi (ana API)

  * Program, DI (Dependency Injection) kayıtları, in-memory SQLite ve veri başlangıç (seeding) işlemleri burada yapılır.
  * Sağlık kontrolü (Health check): `/health`
  * Swagger (Geliştirme ortamı): `/swagger`
* **`testcase.client`** — Vite + React SPA

  * Geliştirme sertifikası ve proxy ayarları `vite.config.js` içinde yapılmıştır (ASP.NET geliştirme sertifikalarını kullanır).
* **`Dockerfile`** — Sunucu için çok aşamalı (multi-stage) imaj tanımı içerir (konteynerde `8080` / `8081` portlarını açar).

---

## Yerel ortamda çalıştırma

**Tercih edilen yöntem:** Çözümü Visual Studio ile açıp başlangıç profilini çalıştırmak.

1. Çözümü Visual Studio’da açın.
2. Başlangıç projesi olarak **`TestCase.Server`**’ı seçin (veya SPA + API’yi aynı anda çalıştırmak isterseniz birden fazla başlangıç projesi ayarlayın).
3. Çalıştırma profili seçin — örneğin: **http**, **https**, **IIS Express** veya **Container (Dockerfile)** seçeneklerinden biri.
4. **F5** (Hata ayıklama) veya **Ctrl+F5** (Doğrudan çalıştırma) tuşlarına basarak uygulamayı başlatın.
