<div align="center">

# Çok Alanlı E-Ticaret Ürün Arama Motoru

**Zone Indexing · Weighted Zone Score · Parametric Search**

Elektronik ürünler için bölgesel indeksleme, ağırlıklı skorlama ve parametrik filtreleme yapan,<br>
algoritmaları sıfırdan C# ile yazılmış bir arama motoru.

<br>

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-19-149ECA?logo=react&logoColor=white)
![Vite](https://img.shields.io/badge/Vite-7-646CFF?logo=vite&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-151_test-2EA44F)
![Vitest](https://img.shields.io/badge/Vitest-71_test-2EA44F?logo=vitest&logoColor=white)

<br>

*Akıllı Bilgi Erişim Sistemleri ve Metin Analitiği — Proje 1.2*

[Özellikler](#-özellikler) ·
[Mimari](#-mimari) ·
[Kurulum](#-kurulum) ·
[Deney Sonuçları](#-deney-sonuçları) ·
[Ekip](#-ekip-ve-modüller)

</div>

---

## Bir bakışta

| 1060 | 7 | 87 | 4 | 18 | 16 | < 1 ms |
|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| ürün | kategori | marka | indeks bölgesi | test sorgusu | deney yapılandırması | arama süresi (medyan) |

Arama altyapısı (ön işleme, ters indeks, skorlama, filtreleme, değerlendirme) **Elasticsearch, Lucene gibi hazır bir arama motoru kullanılmadan** geliştirilmiştir. Projede sepet, ödeme veya üyelik yoktur; odak arama algoritmalarıdır.

---

## ✦ Özellikler

<table>
<tr>
<td width="50%" valign="top">

**Metin ön işleme**
- Türkçe harf dönüşümü: `İNTEL` → `intel`
- Karakter katlama: `kılıf` → `kilif`
- Sayı + birim: `128 GB` → `128gb`
- Model kodları: `i5-14400F` → `i5-14400f`, `i5`, `14400f`
- Türkçe/İngilizce stop-word temizliği

</td>
<td width="50%" valign="top">

**Bölgesel ters indeks**
- Title, Brand, Description, Review için ayrı indeksler
- Postings list (ProductId'ye göre sıralı)
- Terim frekansı (tf) ve belge frekansı (df)
- Uygulama açılışında bir kez kurulur (~36 ms)

</td>
</tr>
<tr>
<td valign="top">

**Weighted Zone Score**
- `0.4·Title + 0.3·Brand + 0.2·Description + 0.1·Review`
- Boolean ve Proportional eşleşme modları
- Ağırlıklar arayüzden canlı değiştirilebilir
- Skorun bölgelere göre dökümü

</td>
<td valign="top">

**Parametrik filtreleme**
- Fiyat aralığı, kategori, marka, minimum puan
- Sözlük tabanlı + ikili aramalı parametrik indeks
- Aynı alan **VEYA**, farklı alanlar **VE**
- Filtreler URL'de, paylaşılabilir

</td>
</tr>
<tr>
<td valign="top">

**Precision analizi**
- 18 test sorgusu, kural tabanlı alakalılık etiketleri
- 8 ağırlık kombinasyonu × 2 mod
- Precision@5 ve Precision@10

</td>
<td valign="top">

**Tahmini CTR ve performans**
- Position-Based Click Model
- Tahmini CTR, beklenen tık, ilk sonuç CTR'si
- Medyan / p95 arama süresi, indeks kurulum süresi

</td>
</tr>
</table>

---

## ✦ Mimari

Backend **katmanlı mimari** ile yazılmıştır. Business katmanı DataAccess'e doğrudan bağımlı değildir; Core'daki arayüzleri kullanır ve somut sınıflar API'de **Dependency Injection** ile bağlanır.

```mermaid
flowchart TB
    UI["React + Vite<br/>(frontend)"] -->|"/api (Vite proxy)"| API

    subgraph Backend["Backend (.NET 10)"]
        API["SearchEngine.API<br/>Controllers · DI"]
        BUS["SearchEngine.Business<br/>Preprocessing · Indexing · Ranking<br/>Filtering · Search · Analytics"]
        DA["SearchEngine.DataAccess<br/>Loaders · Repositories"]
        CORE["SearchEngine.Core<br/>Entities · Interfaces · DTOs"]
        API --> BUS
        API --> DA
        API --> CORE
        BUS --> CORE
        DA --> CORE
    end

    DA --> DATA[("datasets/<br/>products.json<br/>test-queries.json")]
    DA --> EXP[("experiments/<br/>JSON · CSV")]
```

### Arama akışı

```mermaid
flowchart LR
    Q["'samsung kılıf'<br/>+ filtreler + ağırlıklar"] --> P["1 · Ön işleme<br/>[samsung, kilif]"]
    P --> I["2 · Aday toplama<br/>4 bölge indeksi"]
    I --> S["3 · Weighted Zone Score<br/>skorla ve sırala"]
    S --> F["4 · Filtre kesişimi<br/>sıra korunur"]
    F --> G["5 · Sayfalama"]
    G --> R["252 sonuç · 0.2 ms"]
```

Eşit skorlu ürünler önce puana (rating), sonra ürün id'sine göre sıralanır.

<details>
<summary><b>Klasör yapısı</b></summary>

```
akilli-bilgi-erisim-proje/
├── backend/
│   ├── SearchEngine.Core/          Entities, Interfaces, DTOs, Common
│   ├── SearchEngine.Business/      Products, Preprocessing, Indexing, Ranking,
│   │                               Filtering, Search, Analytics
│   ├── SearchEngine.DataAccess/    Loaders, Repositories
│   ├── SearchEngine.API/           Controllers, Program.cs, appsettings.json
│   ├── SearchEngine.Tests/         xUnit birim ve entegrasyon testleri
│   └── SearchEngine.slnx
├── frontend/src/
│   ├── components/  layouts/  pages/  services/
│   └── features/    products, preprocessing, indexing, ranking,
│                    filtering, search, precision, ctr
├── datasets/
│   ├── products.json               1060 ürün
│   └── test-queries.json           18 test sorgusu ve alakalılık etiketleri
└── experiments/
    ├── precision/                  Precision deneyi sonuçları
    └── ctr/                        Tahmini CTR ve süre sonuçları
```

</details>

<details>
<summary><b>Teknolojiler</b></summary>

| Alan | Teknoloji |
|---|---|
| Backend | C#, ASP.NET Core Web API, .NET 10 |
| Frontend | React 19, Vite 7, JavaScript, React Router |
| Grafikler | Recharts |
| Testler | xUnit, Vitest |
| API dokümantasyonu | Swagger / OpenAPI |
| Veri | JSON dosyaları, bellekte indeks (veritabanı yok) |
| Versiyon kontrolü | Git, GitHub (main · develop · feature/*) |

</details>

---

## ✦ Kurulum

> **Not:** Proje Python değil, C# (.NET 10) ve React ile yazılmıştır. `requirements.txt` yerine backend bağımlılıkları `.csproj` dosyalarında, frontend bağımlılıkları `frontend/package.json` dosyasındadır. Sanal ortam, `.env`, ortam değişkeni, veritabanı veya ek veri indirme gerekmez; veri dosyaları repodaki `datasets/` klasöründedir.

Komutlar Windows PowerShell içindir. macOS/Linux'ta `npm.cmd` yerine `npm` yazın.

### 1. Gerekli programlar

| Program | Sürüm | İndirme | Kontrol komutu |
|---|---|---|---|
| Git | Güncel bir sürüm yeterli | [git-scm.com](https://git-scm.com/downloads) | `git --version` |
| .NET SDK | 10.0 (yalnızca Runtime yetmez) | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0) | `dotnet --list-sdks` |
| Node.js (npm ile gelir) | 20.19+ veya 22.12+ | [nodejs.org](https://nodejs.org/) | `node -v` |

Windows'ta .NET sayfasındaki **SDK** bölümünden **x64** yükleyiciyi, Node.js sayfasından
**LTS** sürümünü indirin (ARM işlemcili bilgisayarda Arm64). Kurulumlarda varsayılan
seçenekler yeterlidir.

Kurulumdan sonra yeni bir terminal açın. İlk çalıştırmada paketler indirileceği için internet bağlantısı gerekir.

### 2. Projeyi indirme

```powershell
cd $HOME
git clone https://github.com/efekturgut/akilli-bilgi-erisim-proje.git
cd akilli-bilgi-erisim-proje
```

`cd $HOME` sizi kullanıcı klasörünüze götürür. Başka bir klasör de kullanabilirsiniz.

### 3. Backend (birinci terminal)

```powershell
cd backend/SearchEngine.API
dotnet run
```

Paketler otomatik indirilir ve proje derlenir. `Now listening on: http://localhost:5024` satırı görününce backend hazırdır; bu terminali açık bırakın.

### 4. Frontend (ikinci terminal)

Yeni bir terminal açın. Projeyi başka bir klasöre indirdiyseniz `cd $HOME` yerine o klasöre gidin:

```powershell
cd $HOME
cd akilli-bilgi-erisim-proje/frontend
npm.cmd install
npm.cmd run dev
```

Bu terminali de açık bırakın ve tarayıcıda **http://127.0.0.1:5173** adresini açın.

### 5. Çalıştığını doğrulama

1. `http://localhost:5024/api/health` adresi `{"status":"ok"}` döndürür.
2. `http://127.0.0.1:5173` ana sayfasında "API bağlantısı kuruldu." yazar.
3. "samsung kılıf" araması 252 sonuç verir.

API dokümantasyonu (Swagger): `http://localhost:5024/swagger`

### 6. Durdurma

Her iki terminalde de `Ctrl+C` tuşlarına basın.

### 7. Testler

Önce çalışan uygulamayı durdurun. Komutları proje kök klasöründe (`akilli-bilgi-erisim-proje`) başlatın.

Backend (151 test, xUnit):

```powershell
cd backend
dotnet test
cd ..
```

Frontend (71 test, Vitest; önce 4. adımdaki `npm.cmd install` yapılmış olmalıdır):

```powershell
cd frontend
npm.cmd test
cd ..
```

### 8. Sık hatalar

| Hata | Çözüm |
|---|---|
| `could not create work tree dir ... Permission denied` | Terminal `C:\WINDOWS\system32` gibi korumalı bir klasörde açılmış. `cd $HOME` yazıp `git clone` komutunu yeniden çalıştırın. |
| `Failed to bind to address ... 5024: address already in use` | Port dolu. Açık kalmış backend terminalini `Ctrl+C` ile kapatın. Bulamazsanız aşağıdaki komutları kullanın. |
| `Port 5173 is already in use` | Açık kalmış frontend terminalini aynı şekilde kapatın. |
| `dotnet` komutu bulunamadı, `No .NET SDKs were found` veya `NETSDK1045` | .NET 10 SDK'yı kurup yeni terminal açın. `dotnet --list-sdks` çıktısında `10.0` ile başlayan bir satır olmalıdır. |
| `npm.cmd` bulunamadı veya Node sürümü uyarısı | Node.js'in uygun sürümünü kurup yeni terminal açın; `node -v` ile kontrol edin. |
| `npm.ps1 cannot be loaded because running scripts is disabled` | `npm` yerine `npm.cmd` yazın. |
| Arayüzde "API'ye ulaşılamadı." | Backend terminalinin açık olduğunu ve 5. bölümdeki health adresinin yanıt verdiğini kontrol edin. |
| Vitest başlamıyor (VS Code terminali, küçük `c:\` sürücü harfi) | `frontend` klasörüne büyük harfli yoldan (`C:\...`) girip testi yeniden çalıştırın. |

Portu kullanan programı bulmak için (5173 için numarayı değiştirin):

```powershell
netstat -ano | findstr :5024
```

Son sütundaki sayı PID'dir. Programın kapatılabileceğinden emin olduktan sonra `12345` yerine bu sayıyı yazın:

```powershell
taskkill /PID 12345 /F
```

### Test kapsamı

Backend testleri ön işleme, ters indeks, skorlama, filtreleme (sınır değerleri dahil), gerçek bileşenlerle arama entegrasyonu, Precision@k, tıklama modeli, süre istatistikleri ve controller'ları kapsar.

---

## ✦ Uygulama

| Sayfa | Adres | İçerik |
|---|---|---|
| **Ana sayfa** | `/` | Arama kutusu, API durumu |
| **Arama** | `/search` | Filtre paneli, ağırlık ve mod ayarları, skor ayrıntılı sonuçlar, zayıf eşleşme uyarıları |
| **Ürünler** | `/products` | Filtrelenebilir ürün listesi ve ürün detayı |
| **Metin İşleme** | `/preprocessing` | Serbest metin ve ürün bölgelerinin ön işleme çıktısı |
| **İndeks** | `/indexing` | Bölge istatistikleri, terimin bölgelere göre df'i, postings list |
| **Sıralama** | `/ranking` | Ağırlık paneli ve skor dökümü |
| **Precision** | `/precision` | Kombinasyon grafiği, sorgu × kombinasyon matrisi |
| **Analiz** | `/analysis` | Precision + tahmini CTR + arama süresi birleşik analizi |

<!--
Ekran görüntüleri eklemek için görselleri docs/images/ klasörüne koyup bu yorumu kaldırın:

| Arama | Analiz |
|:---:|:---:|
| ![Arama](docs/images/arama.png) | ![Analiz](docs/images/analiz.png) |
-->

<details>
<summary><b>API uç noktaları</b></summary>

| Yöntem | Uç nokta | Açıklama |
|---|---|---|
| `GET` | `/api/health` | API durumu |
| `GET` | `/api/products` | Sayfalı ve filtreli ürün listesi (`page`, `pageSize`, `category`, `brand`, `minPrice`, `maxPrice`, `minRating`) |
| `GET` | `/api/products/{id}` | Ürün detayı |
| `GET` | `/api/filters/options` | Kategori/marka seçenekleri ve fiyat aralığı |
| `POST` | `/api/preprocessing/analyze` | Metin ön işleme |
| `GET` | `/api/preprocessing/products/{id}` | Ürün bölgelerinin ön işleme çıktısı |
| `GET` | `/api/index/stats` | Bölge indeks istatistikleri |
| `GET` | `/api/index/{zone}/terms` | Bölgedeki terimler (`prefix`, `take`) |
| `GET` | `/api/index/{zone}/postings/{term}` | Terimin postings list'i |
| `GET` | `/api/ranking/weights/default` | Varsayılan bölge ağırlıkları |
| `POST` | `/api/ranking/score` | Ağırlık ve mod ile skorlama |
| `GET` | `/api/search` | Birleşik arama (`q`, `page`, `pageSize`, `mode`, `wTitle`, `wBrand`, `wDescription`, `wReview` + filtreler) |
| `GET` | `/api/experiments/precision/{combinations, queries, latest}` | Precision deneyi verileri |
| `POST` | `/api/experiments/precision/run` | Precision deneyini çalıştırır ve kaydeder |
| `GET` | `/api/experiments/ctr/{parameters, latest}` | Tıklama modeli ve CTR deneyi |
| `POST` | `/api/experiments/ctr/run` | CTR ve süre deneyini çalıştırır ve kaydeder |
| `GET` | `/api/experiments/summary` | Precision + CTR + süre birleşik özeti |

Geçersiz girdilerde API Türkçe mesajla `400 Bad Request` döndürür.

</details>

---

## ✦ Deney Sonuçları

Tüm sayılar gerçek çalıştırmalardan elde edilmiştir; ham sonuçlar [`experiments/`](experiments) klasöründedir.

```mermaid
xychart-beta
    title "Precision@10 — Proportional mod"
    x-axis ["Sadece başlık", "Başlık+Marka", "Varsayılan", "Yorumsuz", "Marka ağ.", "Eşit", "Yorum ağ.", "Açıklama ağ."]
    y-axis "P@10" 0 --> 1
    bar [0.77, 0.77, 0.69, 0.69, 0.66, 0.61, 0.45, 0.39]
```

| Kombinasyon <sub>(Title / Brand / Desc. / Review)</sub> | P@5 | P@10 | Tahmini CTR | İlk sonuç CTR |
|---|:---:|:---:|:---:|:---:|
| Sadece başlık <sub>(1 / 0 / 0 / 0)</sub> | **0.83** | **0.77** | **0.93** | 0.57 |
| Başlık+Marka <sub>(0.5 / 0.5 / 0 / 0)</sub> | 0.82 | **0.77** | **0.93** | **0.60** |
| Varsayılan <sub>(0.4 / 0.3 / 0.2 / 0.1)</sub> | 0.71 | 0.69 | 0.86 | 0.53 |
| Eşit <sub>(0.25 × 4)</sub> | 0.67 | 0.61 | 0.83 | 0.50 |
| Yorum ağırlıklı <sub>(0.1 / 0.1 / 0.1 / 0.7)</sub> | 0.59 | 0.45 | 0.81 | 0.50 |
| Açıklama ağırlıklı <sub>(0.2 / 0.1 / 0.6 / 0.1)</sub> | 0.37 | 0.39 | 0.65 | 0.33 |

<sub>Proportional mod, 1060 ürün, 18 sorgu. 8 kombinasyon × 2 modun tamamı: `experiments/precision/precision-summary.csv`, `experiments/ctr/ctr-summary.csv`.</sub>

### Bulgular

> **Başlık en ayırt edici bölgedir.** Açıklama ve yorum ağırlığı arttıkça isabet düşer; varsayılan ağırlıklar en iyi sonuç değildir (başlık ağırlıklı kombinasyonlar P@5'i ~0.12 artırır).

- **Mod etkisi:** Proportional genelde Boolean'dan iyidir; ancak gürültülü bölgeler ağır basınca Boolean daha iyidir (Açıklama ağırlıklı: Boolean P@10 0.54, Proportional 0.39).
- **Sıra etkisi:** Proportional modda tahmini CTR, Precision ile tutarlıdır ve P@10'un göremediği farkı yakalar. P@10'u eşit olan iki kombinasyondan Başlık+Marka, alakalı ürünü 1. sıraya daha sık koyar (ilk sonuç CTR 0.60 / 0.57). Boolean modda bazı sorgular hiç sonuç döndürmez (varsayılan ağırlıklarda 18 sorgunun 4'ü); bu sorguların tahmini CTR'si 0 olduğundan iki modun CTR değerleri doğrudan karşılaştırılmamalıdır.
- **Performans:** Arama süresi ağırlık kombinasyonundan bağımsızdır; Proportional ~0.17–0.20 ms, Boolean ~0.13 ms (medyan). İndeks kurulumu 35,5 ms (kayıtlı deneyde üç kurulumun medyanı).
- **Hata analizi:** "iphone" ve "1tb ssd" sorgularında birden fazla bölgede eşleşen aksesuar/dizüstü bilgisayarlar öne geçer; "oyuncu monitör" sorgusunda kök bulma olmadığı için "monitör" ile "monitörü" eşleşmez.

<details>
<summary><b>Tahmini CTR modeli (Position-Based Click Model)</b></summary>

| | |
|---|---|
| Tıklama olasılığı | `P(tık, r) = θ(r) × α` |
| Bakma olasılığı | `θ(r) = 1 / log2(r + 1)` → 1. sıra 1.00 · 3. sıra 0.50 · 10. sıra 0.29 |
| Çekicilik | `α = 0.7` (alakalı) · `α = 0.1` (alakasız) |
| Tahmini CTR | `1 − Π(1 − p(r))`, ilk 10 sonuç |

Değerler gerçek kullanıcı verisi değil, açık varsayımlara dayanan **tahmindir.** Süreler ısınma turlarından sonra, kombinasyonlar arasında dönüşümlü ölçülmüştür.

</details>

<details>
<summary><b>Veri setleri</b></summary>

**`datasets/products.json`** — 1060 ürün, 7 kategori, 87 marka. Alanlar: `id`, `title`, `brand`, `description`, `category`, `price`, `rating`, `reviews`.
Kategoriler: Telefon (318), Teknolojik Aksesuarlar (163), Kulaklık (131), Bilgisayar (128), Monitör (111), Akıllı Saat (105), Bilgisayar Bileşenleri (104).
Gerçek marka ve model adlarından şablonla, sabit seed ile üretilmiş **sentetik** bir veri setidir; fiyat, puan ve yorumlar gerçek değildir.

**`datasets/test-queries.json`** — 18 test sorgusu; her birinde kullanıcı niyeti, açık alakalılık kuralı (örn. "samsung telefon" → kategori = Telefon VE marka = Samsung) ve alakalı ürün id'leri. Id'ler açılışta ürün kataloğuyla doğrulanır.

</details>

<details>
<summary><b>Sınırlılıklar</b></summary>

- Veri seti sentetiktir; şablonla üretilen açıklamalar açıklama bölgesinin sonuçlarını etkileyebilir.
- Alakalılık etiketleri insan değerlendirmesiyle değil, açık kurallarla üretilmiştir; başlık/marka kullanan kurallar bu bölgelere hafif avantaj sağlayabilir.
- 18 sorgu ile küçük farklar istatistiksel olarak anlamlı değildir.
- 5 sorguda 10'dan az alakalı ürün vardır (6–9); bu sorgularda P@10 en fazla 0,6–0,9 olabilir.
- Kök bulma (stemming) uygulanmamıştır; Türkçe ekler eşleşmeyi etkileyebilir.
- Türkçe karakterler stop-word kontrolünden önce katlandığı için "ön" → "on" (İngilizce stop-word) olur ve silinir; "şu" → "su" olduğundan "su" kelimesi de silinir.
- Weighted Zone Score terimin bölgede bulunup bulunmadığına bakar; tf-idf kullanılmadığından çok sayıda eşit skor oluşur.

</details>

---

## ✦ Ekip ve Modüller

<table>
<tr>
<th width="50%">Baran Doğrular</th>
<th width="50%">Efe Kağan Turgut</th>
</tr>
<tr>
<td valign="top">

- **M1** Ürün kataloğu ve veri yönetimi · #2
- **M2** Metin ön işleme ve normalizasyon · #3
- **M5** Parametrik filtreleme · #6
- **M7** Ağırlık kombinasyonları ve Precision analizi · #8

</td>
<td valign="top">

- **M0** Ortak proje altyapısı · #1
- **M3** Bölgesel ters indeksleme · #4
- **M4** Weighted Zone Score ve sıralama · #5
- **M6** Arama motoru ve sorgu birleştirme · #7
- **M8** Tahmini CTR ve performans analizi · #9

</td>
</tr>
<tr>
<td colspan="2" align="center"><b>M9</b> · Sistem testleri, rapor ve final — ortak</td>
</tr>
</table>

Her modülün sorumlusu backend, frontend, algoritma, API, test ve dokümantasyon kısımlarını birlikte geliştirmiştir.

### Geliştirme süreci

```mermaid
gitGraph
    commit id: "README"
    branch develop
    checkout develop
    branch foundation
    commit id: "M0"
    checkout develop
    merge foundation id: "#1"
    branch product-catalog
    commit id: "M1"
    checkout develop
    merge product-catalog id: "#2"
    branch zone-indexing
    commit id: "M3"
    checkout develop
    merge zone-indexing id: "#4"
    branch ctr-analysis
    commit id: "M8"
    checkout develop
    merge ctr-analysis id: "#9"
```

- **Branch'ler:** `main` (kararlı sürüm) · `develop` (geliştirme) · `feature/*` (her modül için bir branch)
- Modüller sırayla geliştirilmiş; her modül Pull Request ile `develop`'a merge edilmiştir.
- Commit mesajları `tip(kapsam): açıklama` biçimindedir, örn. `feat(indexing): bölgesel ters indeks ve sorgu servisi eklendi`.

---

<div align="center">
<sub>Akıllı Bilgi Erişim Sistemleri ve Metin Analitiği · Proje 1.2 · Çok Alanlı E-Ticaret Ürün Arama Motoru</sub>
</div>
