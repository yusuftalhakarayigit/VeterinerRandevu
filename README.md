# Patipark Veteriner Randevu Sistemi (VeterinerRandevu)

- **Öğrenci Numarası / Adı Soyadı:** B251210383 — Yusuf Talha Karayiğit
- **Ders Grubu:** 1/B
- **GitHub Bağlantısı:** [https://github.com/yusuftalhakarayigit/VeterinerRandevu](https://github.com/yusuftalhakarayigit/VeterinerRandevu)

---

## 1. Proje Tanıtımı
**Patipark Veteriner Randevu Sistemi**, ASP.NET Core MVC (.NET 10 LTS), Entity Framework Core (Code First + SQLite), ASP.NET Core Identity, REST API ve Model Context Protocol (MCP) kullanılarak geliştirilmiş tam kapsamlı bir veteriner klinik yönetim ve randevu uygulamasıdır.

### Öne Çıkan Özellikler
- **Rol Bazlı Yetkilendirme:** `Admin`, `Veteriner` ve `Uye` rolleri ile tam yetkilendirme.
- **IDOR Koruması:** Üyeler yalnızca kendi evcil hayvanlarını ve randevularını görüntüleyip düzenleyebilir; veterinerler yalnızca kendilerine atanan randevuları yönetebilir.
- **İstemci ve Sunucu Tarafı Doğrulama:** Data Annotations, HTML5 doğrulamaları ve iş kuralı kontrolleri (geçmiş tarihe randevu engeli, bugünden ileri doğum tarihi engeli, aşı tarihinden önce sonraki doz engeli, hekim müsaitlik ve çakışma kontrolü).
- **Ortak Servis Katmanı (`AppointmentService`):** İş kuralları MVC, REST API ve MCP sunucusunda tek merkezden yönetilir.

### Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10 LTS)
- **Veritabanı:** SQLite (`vetcare.db`) + Entity Framework Core (Code First Migrations)
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **Arayüz:** Bootstrap 5, Razor Views
- **API:** ASP.NET Core Web API (LINQ + DTO)
- **Yapay Zekâ Entegrasyonu:** `ModelContextProtocol.AspNetCore` (MCP Server — `/mcp`)

---

## 2. Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    IdentityUser ||--o{ Pet : "sahip olur"
    IdentityUser ||--o| Vet : "hesap"
    Pet ||--o{ VaccineRecord : "aşı geçmişi"
    Pet ||--o{ Appointment : "randevu alır"
    Vet ||--o{ VetAvailability : "müsaitlik saatleri"
    Vet ||--o{ VetServiceItem : "verebildiği hizmetler"
    Service ||--o{ VetServiceItem : "atanır"
    Vet ||--o{ Appointment : "muayene eder"
    Service ||--o{ Appointment : "kapsar"

    Pet {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        datetime BirthDate
        decimal WeightKg
        string PhotoUrl
    }
    VaccineRecord {
        int Id PK
        int PetId FK
        string VaccineName
        datetime DateAdministered
        datetime NextDueDate
        string Notes
    }
    Vet {
        int Id PK
        string UserId FK
        string FullName
        string Specialty
        string Phone
    }
    Service {
        int Id PK
        string Name
        int DurationMinutes
        decimal Price
    }
    VetAvailability {
        int Id PK
        int VetId FK
        DayOfWeek DayOfWeek
        TimeSpan StartTime
        TimeSpan EndTime
    }
    VetServiceItem {
        int VetId FK
        int ServiceId FK
    }
    Appointment {
        int Id PK
        string OwnerId FK
        int PetId FK
        int VetId FK
        int ServiceId FK
        datetime AppointmentDate
        decimal Price
        string Status
        string ExaminationNote
    }
```

---

## 3. Ekran Görüntüleri

### Ana Sayfa
<img width="1920" height="895" alt="anamenu" src="[https://github.com/user-attachments/assets/64da99bc-33c4-4684-87fe-09ec5d4724d4](https://github.com/user-attachments/assets/64da99bc-33c4-4684-87fe-09ec5d4724d4)" />

### Admin Yönetim Paneli
<img width="1920" height="900" alt="admin1" src="[https://github.com/user-attachments/assets/25719a2d-325e-4618-99d0-c962b064b0af](https://github.com/user-attachments/assets/25719a2d-325e-4618-99d0-c962b064b0af)" />
<img width="1920" height="916" alt="admin2" src="[https://github.com/user-attachments/assets/a0f01605-8b79-4706-8ac8-945ef46cf242](https://github.com/user-attachments/assets/a0f01605-8b79-4706-8ac8-945ef46cf242)" />

### Evcil Hayvanlarım ve Aşı Takibi
<img width="1549" height="761" alt="kopek1" src="[https://github.com/user-attachments/assets/6adea1ae-b7dc-4d69-8298-f86479dac485](https://github.com/user-attachments/assets/6adea1ae-b7dc-4d69-8298-f86479dac485)" />

---

## 4. REST API Uçları ve Örnek İstek / Cevap

Veritabanındaki veriler üzerinde LINQ sorguları ile çalışan ve DTO döndüren REST API uçları `Controllers/Api/ClinicApiController.cs` içinde tanımlanmıştır.

| Metot | Uç Nokta | Açıklama | Durum Kodları |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/ClinicApi/vets` | Tüm veteriner hekimleri listeler | `200 OK` |
| `GET` | `/api/ClinicApi/services/report` | Hizmet türüne göre randevu sayısı ve onaylı/tamamlanan ciro raporunu döner | `200 OK` |
| `GET` | `/api/ClinicApi/pets/{petId}/vaccines` | İlgili evcil hayvanın aşı geçmişini ve sonraki doz tarihlerini döner | `200 OK`, `404 NotFound` |

### Örnek REST API Çıktısı
<img width="1020" height="219" alt="restapi_ornek1" src="[https://github.com/user-attachments/assets/3852c902-daa8-46a5-b3b3-914760b2a1c6](https://github.com/user-attachments/assets/3852c902-daa8-46a5-b3b3-914760b2a1c6)" />

---

## 5. MCP Sunucusu ve Araçları (`/mcp`)

Uygulama, yapay zekâ asistanlarının doğrudan çağırabileceği 3 adet MCP aracı sunar. `/mcp` ucu yetkilendirme ile korunur (`RequireAuthorization()` + API Key desteği) ve tüm araçlar MVC/API ile aynı `AppointmentService` iş kurallarını kullanır.

| Araç Adı | Parametreler | Açıklama |
| :--- | :--- | :--- |
| `uygun_saatler` | `hizmetId`, `tarih` | Belirtilen hizmet ve tarih için uygun veteriner hekim ve saatleri listeler. |
| `asi_takvimi` | `hayvanAdi` | Kullanıcının yetkisi dahilindeki evcil hayvanın geçmiş ve yaklaşan aşılarını döner. |
| `randevu_olustur` | `petId`, `hizmetId`, `vetId`, `tarihSaat` | **Veri yazan araç.** `Bekliyor` durumunda randevu oluşturur; çakışma varsa nedenini açıklar. |

*(MCP Inspector bağlantı/test ekran görüntülerini de bu başlığın altına sürükleyip bırakabilirsin.)*

---

## 6. Kurulum ve Çalıştırma
```bash
git clone https://github.com/yusuftalhakarayigit/VeterinerRandevu.git
cd VeterinerRandevu
dotnet restore
dotnet ef database update
dotnet run
```
