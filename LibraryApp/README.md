# Tapşırıq 3 — LibraryApp
Entities: Author, Book, Member, Loan və cədvəl görünüşü modelləri. DataAccess: BookRepository, MemberRepository, LoanRepository (ADO.NET). Business: LoanService. UI: Windows Forms.
İcarə qaydaları: aktiv icarə ReturnDate IS NULL deməkdir. Üzvün 3 aktiv icarəsi olduqda dördüncü rədd olunur. İcarə yoxlaması və əlavə etmə eyni tranzaksiyadadır. Kitab və üzv sətirlərinin kilidlənməsi tətbiq daxilində paralel icarələri idarə edir; filtered UNIQUE index bazada eyni kitabın iki aktiv icarəsini də qadağan edir. Üzv limiti LoanService vasitəsilə qorunur, birbaşa SQL INSERT həmin qaydanı keçə bilər.
Qaytarma qeydi silmir, ReturnDate doldurulur. Müəllif, kitab, üzv üçün nümunə məlumatlar SQL skriptindədir; onların ayrıca CRUD ekranları tapşırıqda tələb edilmir.
## İşə salma
1. Windows-da Visual Studio 2022 (və ya uyğun versiya), .NET desktop development workload, .NET Framework 4.8 Developer Pack, SQL Server Database Engine və SSMS quraşdırın.
2. SSMS-də öz SQL Server instansınıza Windows Authentication ilə qoşulun. Database/Setup.sql faylını açıb Execute edin. Skript yeni baza yaradır; mövcud cədvəlləri silmir.
3. .sln faylını Visual Studio ilə açın. UI/App.config daxilində Data Source=. hissəsini SSMS-də istifadə etdiyiniz server adı ilə əvəz edin (məsələn .\SQLEXPRESS və ya (localdb)\MSSQLLocalDB — baza həmin instansiyada yaradılmalıdır).
4. Solution Explorer-də UI layihəsinə sağ klik → Set as Startup Project. Build → Build Solution (Ctrl+Shift+B), sonra F5.
5. Entities, DataAccess, Business class library layihələri build zamanı DLL yaradır; UI onların ProjectReference-lərindən istifadə edir. Xarici NuGet paketi tələb olunmur.

**Yoxlama məhdudiyyəti:** Windows/Visual Studio/SQL Server mühitində build və icra yoxlaması aparılmayıb. Aşağıdakı ssenarilər yerli mühitdə yoxlanmalıdır.

## Test ssenariləri
- Aysel və bir kitab seç → İcarəyə ver. Kitabın vəziyyəti İcarədə olur, tarix görünür.
- Eyni kitabı başqa üzvə verməyə çalış → rədd.
- Aysel üçün fərqli iki kitab daha ver (cəmi 3); dördüncü kitabı verməyə çalış → rədd.
- Ayselin bir aktiv icarəsini seç → Qaytar. ReturnDate dolur, kitab mövcud olur.
- Aysel üçün yeni kitab icarəyə ver → qəbul edilir.
- Qaytarılmış icarəni yenidən qaytarmağa çalış → rədd.
- Proqramı bağla və yenidən aç → məlumatlar SQL Server-də qalır.
