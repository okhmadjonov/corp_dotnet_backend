# D&S backend (.NET 10)

Kiyim lekalolari (tikish andozalari) do'koni uchun API: katalog, savatcha, buyurtma, xaridlar va yopiq lekalo fayllari.
4 til: o'zbekcha (lotin), ўзбекча (кирилл), русский, English.

- Endpoint'lar: [docs/API.md](docs/API.md)
- Ish rejasi: [docs/ROADMAP.md](docs/ROADMAP.md)

## Texnologiyalar

.NET 10 · ASP.NET Core · EF Core 10 + PostgreSQL (Npgsql) · ASP.NET Identity + JWT (refresh token httpOnly cookie'da) ·
MediatR 12.5 · FluentValidation · SkiaSharp (rasmlar → WEBP) · Serilog · Swagger · xUnit.

## Tuzilish (Clean Architecture)

```
DS.Domain        modellar, enum'lar, konstantalar (rollar, tillar)
DS.Application   Operations/<Feature>/Commands|Queries — MediatR handler'lar, validatorlar, Vm'lar
DS.Persistence   DSDbContext, Fluent API konfiguratsiyalari, migratsiyalar, seed
DS.WebApi        controller'lar, middleware, JWT, fayl saqlash, Swagger
DS.WebApi.Tests  integration testlar (vaqtinchalik test bazada)
```

## Ishga tushirish

1. PostgreSQL'da baza yarating (masalan `ds`).
2. `DS.WebApi/appsettings.Example.json` dan nusxa oling → `DS.WebApi/appsettings.json` va to'ldiring:
   - `ConnectionStrings:DSDatabase`
   - `JwtSettings:SecretKey` — kamida 32 belgili tasodifiy satr
   - `SuperAdmin:PhoneNumber` (998XXXXXXXXX), `SuperAdmin:Password`, `SuperAdmin:FullName`
   - `Cors:Origins` — sayt va admin panel manzillari

   `appsettings.json` git'ga qo'shilmaydi (sirlar). Development muhitida `appsettings.Development.json` ustun turadi.
3. Migratsiya + boshlang'ich ma'lumotlar (tillar, jinslar, fasllar, yosh kategoriyalari, kiyim turlari, rollar, super admin):
   ```bash
   dotnet run --project DS.WebApi/DS.WebApi.csproj seed
   ```
4. Ishga tushirish:
   ```bash
   dotnet run --project DS.WebApi/DS.WebApi.csproj
   ```
   API: `http://localhost:8001/api/v1`, Swagger: `http://localhost:8001/swagger` (`UseSwagger: true` bo'lsa).

## Fayllar

| Sozlama | Standart | Nima |
|---|---|---|
| `Storage:PublicPath` | `static/` | mahsulot rasmlari, `/static/...` orqali ochiq |
| `Storage:PrivatePath` | `private_files/` | lekalo fayllari — faqat API orqali, xarid tekshiruvi bilan |

Ikkala papka ham git'da yo'q; serverda zaxira nusxasini oling.

## Testlar

```bash
dotnet test DS.WebApi.Tests
```
Testlar `appsettings.json` dagi ulanishdan foydalanib vaqtinchalik `ds_test_xxxx` baza yaratadi va oxirida o'chiradi
(PostgreSQL ishlab turishi kerak).

## Migratsiya qo'shish

```bash
dotnet ef migrations add <Nom> --project DS.Persistence/DS.Persistence.csproj --startup-project DS.WebApi/DS.WebApi.csproj
```

## Deploy eslatmalari

- Linux'da SkiaSharp uchun `SkiaSharp.NativeAssets.Linux.NoDependencies` allaqachon ulangan.
- HTTPS'da sayt va API turli domenda bo'lsa: `RefreshCookie:SameSite = None`.
- To'lov (Payme / Click) hali ulanmagan: admin panelda buyurtma qo'lda "to'langan" qilinadi.
