# D&S backend (.NET 10, Clean Architecture)

Lekalo (kiyim tikish andozasi) sotadigan sayt uchun backend.
Eski `corp_drf_backend` (Django) dan g'oya olinadi, lekin mantiq yangi (pastda).
Ish rejasi va qayerda ekanimiz: [docs/ROADMAP.md](docs/ROADMAP.md).

## Ishlash tartibi
- 0–1 bosqichlarni foydalanuvchi o'zi yozgan (Claude yo'naltirgan). 2026-12-22 dan foydalanuvchi so'rovi bilan
  2–8 bosqichlarni Claude o'zi yozadi; to'lov (11-bosqich: Payme/Click, `Payment`) ga tegilmaydi.
- Javoblar o'zbek tilida, qisqa, qadamma-qadam. Foydalanuvchi: Windows, Git Bash, VS Code.
- `appsettings.json` / `appsettings.Development.json` ichini o'qimaslik va chop etmaslik (sirlar).

## Biznes mantiq
- Mahsulot = lekalo: tayyor kiyimning 1–2 ta ochiq rasmi + to'liq lekalo (PDF yoki rasm fayllari, yopiq).
- Filtrlar: Jins (Erkak, Ayol, Bolalar) → har jinsning o'z yosh kategoriyalari; 4 fasl (ko'pga-ko'p);
  kiyim turi (ko'ylak, shim...).
- Tekin lekalolar bor (Price = 0).
- Tillar: uz (lotin), uz-Cyrl, ru, en. `Language` + `...Translate` jadvallari, til `Accept-Language` dan olinadi.
- Ro'yxatdan o'tish telefon raqam bilan (SMS tasdiqlash keyinroq).
- Savatcha → checkout (login shart) → `Order`. Payme/Click keyinroq; ungacha admin `Pending`
  buyurtmani `Paid` qiladi.
- Yuklab olish ruxsati faqat `Purchase` jadvali orqali (Source: Free | Order | AdminGrant).
- Fasllar va jinslar seed bilan yoziladi (admin o'zgartirmaydi); yosh kategoriyalari va kiyim turlarini admin boshqaradi.
- Sevimlilar va profil bor.

## Texnik qarorlar
- .NET 10 (LTS). Faqat bepul kutubxonalar: MediatR **12.5.0** (13+ pullik), FluentValidation, EF Core 10 + Npgsql,
  Serilog, Asp.Versioning 10 (`.AddMvc()` shart), Swashbuckle 10 (Microsoft.OpenApi 2.x).
- **AutoMapper ishlatilmaydi** (14.0.0 da 3 ta yuqori zaiflik, tuzatilgani pullik): Dto'da `ToCommand(...)` metodi, Vm qo'lda.
- `Microsoft.*` paketlar faqat **10.0.x** (11.x net10.0 bilan ishlamaydi).
- Backend porti **8001** (`launchSettings` http profili). Sozlamalar: `appsettings.json` git'da yo'q, namuna `appsettings.Example.json`.
- ASP.NET Identity (`User : IdentityUser<Guid>`, `Role : IdentityRole<Guid>`) + JWT access token (15 daqiqa,
  javobda, front xotirada saqlaydi) + refresh token faqat httpOnly cookie'da (bazada hash, rotation, `X-App`: admin/site).
- Rollar: SuperAdmin, Operator, Customer.
- Id'lar Guid. Route: `api/v{version:apiVersion}/[controller]` → `/api/v1/...` (kichik harf). Admin endpoint'lar: `/api/v1/admin/...`.
  Frontlar yangi API'ga moslashtiriladi. Endpoint ro'yxati: [docs/API.md](docs/API.md).
- Soft delete: `ISoftDeletable` jadvallarga global filtr (`ApplySoftDeleteFilter`); o'chirish = `entity.IsDeleted = true`
  (Remove() emas). Unique faqat tirik qatorlar orasida: `HasFilter("is_deleted = false")`.
- Audit avtomatik (`DSDbContext.ApplyAudit`): CreatedAt/UpdatedAt/DeletedAt va DefaultTable'da *ById. Handler'da qo'lda yozilmaydi.
- DB nomlari snake_case (`EFCore.NamingConventions`), konfiguratsiya `DS.Persistence/Configurations/` (Fluent API, Domain'da atribut yo'q).
- Identity: `AddIdentityCore` (cookie yo'q), UserName = telefon (998XXXXXXXXX), parol >= 8 + raqam, lockout 5 urinish / 15 daq.
- Seed: `dotnet run --project DS.WebApi/DS.WebApi.csproj seed` (migratsiyani ham qo'llaydi, qayta ishga tushirish xavfsiz).
- Migratsiya: `dotnet ef migrations add <Nom> --project DS.Persistence/DS.Persistence.csproj --startup-project DS.WebApi/DS.WebApi.csproj`
- Lekalo fayllari `static` papkada turmaydi (private), faqat endpoint orqali, `Purchase` tekshiruvi bilan beriladi.
  Fayllar: `IFileStorage` (`Storage:PublicPath` / `Storage:PrivatePath`), rasmlar `IImageProcessor` (SkiaSharp → WEBP 1600 + 400 px).
  Fayl turi kengaytmadan emas, baytlardan (`FileSignature`).
- Katalog kartochkalari bitta joyda: `Operations/Catalog/Common/ProductCards` (`Visible()` — faol lekalo + faol kategoriya/tur).
- Tarjima: admin `{ "uz", "uz-Cyrl", "ru", "en" }` lug'ati (`LanguageMap.ToDictionary/Sync`, validatsiya `TranslatedName`),
  sayt — `LanguageMap.Pick` (yo'q bo'lsa uz).
- Testlar: `dotnet test DS.WebApi.Tests` (vaqtinchalik baza). Har bosqich testlar yashil bo'lgach commit + push.

## Kod uslubi (foydalanuvchi namunasi)
- `DS.Domain/Models` — modellar `DefaultTable` / `EmptyTable` dan meros oladi.
- `DS.Application/Operations/<Feature>/Commands|Queries/<Amal>/` papkasida 5 fayl:
  `XCommand|XQuery`, `XDto` (`ToCommand()` bilan), `XHandler`, `XValidator`, `XVm`.
- Handler'lar `IDSDbContext` ni ishlatadi; xatolar `Common/Exceptions` (NotFound, Conflict, Credential, FileContent).
- `DS.WebApi/Controllers` `BaseController` dan meros oladi (`Mediator`, `UserId`).
- `Startup.cs` + `Program.cs` (`seed` argumenti), `CustomExceptionHandlerMiddleware`.
- Eski namuna kodning backup'i repoda yo'q (birinchi kompyuterda: `ds/_backup/`).

## Bog'liq repolar (github.com/okhmadjonov)
- `corp_front` (sayt, Vite + React + TS): alifshop.uz kabi tuzilish (faqat ilhom, brendi ko'chirilmaydi),
  asosiy rang burgundy, logo "D&S".
- `corp_admin` (admin panel, xuddi shu stack).
- `corp_drf_backend` (eski Django backend, manba sifatida).
