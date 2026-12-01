# Tapşırıq 1 — Qiymət idarəetməsi
Dörd qat: Entities (modellər), DataAccess (ADO.NET və parametrli SQL), Business (GradeService), UI (Windows Forms).
Təkrar qiymət üçün seçilmiş qayda: yeni qeyd əlavə edilmir, xəta göstərilir; mövcud qeyd Yenilə düyməsi ilə dəyişdirilir. SQL UNIQUE və CHECK məhdudiyyətləri əlavə qoruma verir.
## İşə salma
1. Windows-da Visual Studio 2022 (və ya uyğun versiya), .NET desktop development workload, .NET Framework 4.8 Developer Pack, SQL Server Database Engine və SSMS quraşdırın.
2. SSMS-də öz SQL Server instansınıza Windows Authentication ilə qoşulun. Database/Setup.sql faylını açıb Execute edin. Skript yeni baza yaradır; mövcud cədvəlləri silmir.
3. .sln faylını Visual Studio ilə açın. UI/App.config daxilində Data Source=. hissəsini SSMS-də istifadə etdiyiniz server adı ilə əvəz edin (məsələn .\SQLEXPRESS və ya (localdb)\MSSQLLocalDB — baza həmin instansiyada yaradılmalıdır).
4. Solution Explorer-də UI layihəsinə sağ klik → Set as Startup Project. Build → Build Solution (Ctrl+Shift+B), sonra F5.
5. Entities, DataAccess, Business class library layihələri build zamanı DLL yaradır; UI onların ProjectReference-lərindən istifadə edir. Xarici NuGet paketi tələb olunmur.

**Yoxlama məhdudiyyəti:** Windows/Visual Studio/SQL Server mühitində build və icra yoxlaması aparılmayıb. Aşağıdakı ssenarilər yerli mühitdə yoxlanmalıdır.

## Test ssenariləri
- Aysel / C# / 80 əlavə et; həmin cüt üçün yenidən əlavə et → rədd.
- Aysel / DevOps / 90 əlavə et → orta bal 85.
- C# sətrini seç, 100 et, Yenilə → orta bal 95.
- DevOps sətrini seç və sil → orta bal 100.
- Qiyməti olmayan tələbə seç → Qiymət yoxdur.
- 0 və 100 qəbul edilir; 0–100 xaricində UI icazə vermir, servis və SQL də rədd edir.
