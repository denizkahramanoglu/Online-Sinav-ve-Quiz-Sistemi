# Online Sınav ve Quiz Sistemi (Online Exam System)

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)
![React](https://img.shields.io/badge/React-Vite-61DAFB?style=flat&logo=react&logoColor=black)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-EF%20Core-4169E1?style=flat&logo=postgresql&logoColor=white)
![xUnit](https://img.shields.io/badge/Tests-xUnit%20(8%20Passing)-2ea44f?style=flat)

ASP.NET Core 9 Web API, PostgreSQL ve React (Vite) kullanılarak geliştirilmiş; rol bazlı yetkilendirme, **Server-Sent Events (SSE)** tabanlı canlı yönetici panosu, otomatik puanlama ve xUnit birim testleri içeren full-stack çevrimiçi sınav platformu.

---

## Özellikler

- **Kimlik Doğrulama & Güvenlik:** Kayıt, giriş, BCrypt şifre hashleme, JWT Bearer Authentication ve rol bazlı yetkilendirme (`Teacher`, `Student`).
- **Sınav & Soru Yönetimi (Öğretmen):** Sınav CRUD işlemleri, aktif/pasif durum kontrolü ve çoktan seçmeli soru ekleme/silme.
- **Arama, Filtreleme & Sayfalama:** Sınav başlığı/açıklamasına göre arama, aktiflik filtresi ve sayfalama desteği.
- **Sınav Çözme & Otomatik Puanlama (Öğrenci):** Geri sayım sayacı (süre dolduğunda otomatik teslim), anlık puan hesaplama ve geçmiş sonuçlar listesi.
- **Canlı Yönetici Panosu (SSE):** Öğrenciler sınavı tamamladığında istatistiklerin ve son gönderimlerin sayfa yenilenmeden anlık güncellenmesi.
- **Otomatik Veri Yükleme (`DbSeeder`):** İlk çalıştırmada veritabanı migrasyonlarını uygular ve örnek kullanıcı, sınav ve soruları otomatik ekler.
- **Global Hata Yönetimi:** `GlobalExceptionMiddleware` ile standart JSON hata yanıtları.

---

## Teknoloji Yığını

| Katman | Teknolojiler |
| --- | --- |
| **Backend** | ASP.NET Core 9 Web API, Entity Framework Core, Npgsql (PostgreSQL) |
| **Güvenlik** | JWT Bearer, BCrypt.Net, Role-Based Authorization |
| **Gerçek Zamanlı** | Server-Sent Events (SSE / `EventSource`) |
| **Frontend** | React, Vite, React Router, Axios |
| **Test** | xUnit, EF Core InMemory |

---

## Proje Yapısı

```text
OnlineExamSystem/
├── OnlineExam.Api/          # .NET 9 Web API, Entity, Controller, SSE, Middleware ve DbSeeder
├── OnlineExam.Tests/        # xUnit birim testleri (Auth, BCrypt, JWT, Exam CRUD, Puanlama)
├── online-exam-client/      # React + Vite istemci uygulaması
└── OnlineExamSystem.sln     # .NET çözüm dosyası
```

---

## Kurulum ve Çalıştırma

### 1. Repoyu Klonlayın
```bash
git clone [https://github.com/denizkahramanoglu/Online-Sinav-ve-Quiz-Sistemi.git](https://github.com/denizkahramanoglu/Online-Sinav-ve-Quiz-Sistemi.git)
cd Online-Sinav-ve-Quiz-Sistemi
```

### 2. Backend (.NET 9 Web API)
`OnlineExam.Api/appsettings.Development.json` dosyasını oluşturup PostgreSQL bağlantı bilgilerinizi ve JWT anahtarınızı girin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=online_exam_db;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "EnAz32KarakterlikGucluBirGizliAnahtar123456!",
    "Issuer": "OnlineExamApi",
    "Audience": "OnlineExamClient"
  }
}
```

API'yi başlatın (migrasyonlar ve demo veriler otomatik yüklenir):
```bash
cd OnlineExam.Api
dotnet run
```
> Backend varsayılan olarak `http://localhost:5086` adresinde çalışır.

### 3. Frontend (React + Vite)
```bash
cd online-exam-client
npm install
npm run dev
```
> Frontend varsayılan olarak `http://localhost:5173` adresinde çalışır.

### 4. Birim Testleri (xUnit)
Proje kök dizinindeyken:
```bash
dotnet test
```
Kimlik doğrulama (`AuthControllerTests`) ve sınav/puanlama (`ExamAndSubmissionTests`) senaryolarını kapsayan **8 birim testi** çalışır.

---

## Temel API Uç Noktaları

| Metot | Uç Nokta | Yetki | Açıklama |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Herkese Açık | Yeni kullanıcı kaydı (`Teacher` / `Student`) |
| `POST` | `/api/auth/login` | Herkese Açık | Giriş yapma ve JWT token alma |
| `GET` | `/api/exams` | Herkese Açık | Arama, filtreleme ve sayfalama ile sınav listesi |
| `POST` | `/api/exams` | `Teacher` | Yeni sınav oluşturma |
| `POST` | `/api/exams/{id}/questions` | `Teacher` | Sınava soru ekleme |
| `POST` | `/api/submissions/exams/{id}` | `Student` | Sınavı teslim etme ve otomatik puanlama |
| `GET` | `/api/submissions/my` | `Student` | Öğrencinin geçmiş sınav sonuçları |
| `GET` | `/api/dashboard/stream` | SSE Akışı | Canlı yönetici panosu veri akışı |

---

## Demo Hesaplar (`DbSeeder`)

| Rol | E-posta | Şifre |
| --- | --- | --- |
| **Öğretmen** | `teacher@nku.edu.tr` | `Password123!` |
| **Öğrenci** | `student@nku.edu.tr` | `Password123!` |

---

## Ekran Görüntüleri

### 1. Giriş Ekranı
![Giriş Ekranı](screenshots/login.png)

### 2. Sınav Listesi, Arama ve Filtreleme
![Sınav Listesi](screenshots/exams.png)

### 3. Sınav Düzenleme ve Soru Yönetimi (Öğretmen)
![Sınav Düzenleme ve Soru Yönetimi](screenshots/edit-exam.png)

### 4. Sınav Çözme Ekranı (Öğrenci)
![Sınav Çözme Ekranı](screenshots/take-exam.png)

### 5. Canlı Yönetici Panosu (SSE)
![Canlı Yönetici Panosu](screenshots/dashboard.png)

---

## Yapay Zekâ Aracı Kullanımı

Bu projenin geliştirme sürecinde mimari planlama, hata ayıklama (ör. CORS, JWT yetkilendirme ve SSE akış yönetimi), xUnit birim test senaryolarının kurgulanması ve dokümantasyonun düzenlenmesi aşamalarında yapay zekâ araçlarından destek alınmıştır. Üretilen tüm kodlar incelenmiş, proje yapısına uygun şekilde uyarlanmış ve yerel ortamda uçtan uca test edilerek doğrulanmıştır.