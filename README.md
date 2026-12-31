# VAXT

ASP.NET Core MVC, .NET 10, EF Core və SQL Server Express.

## İşə salmaq

.NET 10 SDK və SQL Server Express tələb olunur. Standart bağlantı Windows autentifikasiyası ilə `localhost\SQLEXPRESS` serverindəki `VaxtWatchDb` bazasına qurulur. Lokal sertifikata etibar parametri inkişaf mühiti üçündür. Fərqli mühitdə `ConnectionStrings__DefaultConnection` dəyişənini təyin edin.

Layihənin kök qovluğunda PowerShell ilə işlədin.

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update --project WatchSite.Web
dotnet run --project WatchSite.Web --launch-profile http
```

[Ana səhifə](http://localhost:5097) açıldıqdan sonra ilkin kataloqla yoxlama üçün başqa terminalda bu əmri işlədin.

```powershell
./tests/Smoke.ps1
```

## Struktur

- `Data` qovluğunda DbContext, ilkin məlumatlar və miqrasiyalar yerləşir.
- `Services/Interfaces` servis müqavilələrini saxlayır. Servislər `Program.cs` faylında qeydiyyatdan keçir.
- `ViewComponents` səhifə bölmələrini və ümumi menyu, altbilgi və səbət pəncərəsini göstərir. Home və Catalog səhifələrində başlıq və komponent çağırışları yerləşir. Razor görünüşləri `Views/Shared/Components` qovluğundadır.
- `wwwroot/assets` orijinal şəkilləri, CSS, Sass, JavaScript və Owl Carousel fayllarını saxlayır.
- Səbətdə məhsul identifikatorları və sayları 30 günlük qorunan cookie-də saxlanır. Qiymətlər SQL Server-dən oxunur.
- Abunə forması ünvanları bazaya yazır. E-poçt göndərmə xidməti qoşulmayıb.
