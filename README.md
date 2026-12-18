# VeterinerRandevu
@'
# Patipark Veteriner Randevu Sistemi (VeterinerRandevu)

- B251210383 — Yusuf Talha Karayiğit
- **Ders Grubu:1/B
- **GitHub Bağlantısı:** https://github.com/yusuftalhakarayigit/VeterinerRandevu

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
