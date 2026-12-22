# D&S — ish rejasi (qadamlar)

Har qadamning raqami bor. Claude'ga "**2.4 dayman**" desangiz, u qayerda ekaningizni tushunadi.
Qadam tugagach, `Holat` ustunida ⬜ ni ✅ ga o'zgartiring va commit qiling.

Ishlash tartibi: Claude buyruq yoki kodni tushuntiradi, siz bajarasiz, Claude tekshiradi.

---

## Bosqich 0 — Tayyorgarlik

| # | Qadam | Holat |
|---|---|---|
| 0.0 | Namuna koddagi musorni tozalash (BB o'yin kodi), namespace `DS.*` | ✅ |
| 0.1 | 4 ta `.csproj` → `net10.0` | ✅ |
| 0.2 | ProjectReference: Application→Domain, Persistence→Application, WebApi→Application+Persistence | ✅ |
| 0.3 | Domain paketlari (Identity.Stores) | ✅ |
| 0.4 | Application paketlari (MediatR 12.5, FluentValidation, EF Core, Serilog, JWT; AutoMapper olib tashlandi) | ✅ |
| 0.5 | Persistence paketlari (Npgsql EF Core, Identity.EntityFrameworkCore, EF Design) | ✅ |
| 0.6 | WebApi paketlari (Serilog.AspNetCore, Asp.Versioning, Swashbuckle, JwtBearer, EF Design) | ✅ |
| 0.7 | `appsettings.json` ni repodan chiqarish (`git rm --cached`), `appsettings.Example.json` yaratish | ✅ |
| 0.8 | PostgreSQL'da baza yaratish, connection string, `dotnet build` xatosiz | ✅ |
| 0.9 | Commit + push | ✅ |

## Bosqich 1 — Domain va baza

| # | Qadam | Holat |
|---|---|---|
| 1.1 | `DefaultTable` / `EmptyTable` ni tuzatish (DatabaseGenerated atributlarini olib tashlash, `DeletedAt`, `DeletedBy`) | ✅ |
| 1.2 | `User : IdentityUser<Guid>`, `Role : IdentityRole<Guid>` | ✅ |
| 1.3 | `Language` | ✅ |
| 1.4 | `Gender`, `Season`, `AgeCategory`, `ClothingType` + `...Translate` | ✅ |
| 1.5 | `Product`, `ProductTranslate`, `ProductSeason`, `ProductImage`, `ProductFile` | ✅ |
| 1.6 | `RefreshToken` | ✅ |
| 1.7 | `Favorite`, `CartItem`, `Order`, `OrderItem`, `Purchase` | ✅ |
| 1.8 | `DSDbContext : IdentityDbContext<User, Role, Guid>`, DbSet'lar, `IEntityTypeConfiguration` (soft delete filtri, partial unique, decimal) | ✅ |
| 1.9 | `SaveChangesAsync` ichida audit (Created/Updated/Deleted At va By avtomatik) | ✅ |
| 1.10 | Birinchi migratsiya + `database update` | ✅ |
| 1.11 | Seed: tillar, jinslar, fasllar, rollar, super admin | ✅ |
| 1.12 | Commit + push | ✅ |

## Bosqich 2 — Auth (Identity + JWT + refresh cookie)

| # | Qadam | Holat |
|---|---|---|
| 2.1 | `JwtSettings`, `TokenManager` (access 15 daqiqa) | ✅ |
| 2.2 | Startup: Identity, JwtBearer, CORS (aniq origin'lar + AllowCredentials) | ✅ |
| 2.3 | Register (telefon raqam + parol) | ✅ |
| 2.4 | Login: access token javobda, refresh token httpOnly cookie'da (`X-App`: admin/site) | ✅ |
| 2.5 | Refresh: rotation, hash, qayta ishlatilsa barcha sessiyalarni yopish | ✅ |
| 2.6 | Logout | ✅ |
| 2.7 | Me (joriy foydalanuvchi) | ✅ |
| 2.8 | Rollar bo'yicha ruxsat: policy `Admin` (SuperAdmin, Operator), `SuperAdmin` | ✅ |
| 2.9 | Xato formatini yakunlash (validatsiya, 401/403/404/409) | ✅ |
| 2.10 | Commit + push | ✅ |

## Bosqich 3 — Lookup jadvallar

| # | Qadam | Holat |
|---|---|---|
| 3.1 | Tilni aniqlash: `Accept-Language` → `ICurrentLanguage` (topilmasa `uz`) | ✅ |
| 3.2 | GET tillar | ✅ |
| 3.3 | GET jinslar, fasllar (faqat o'qish) | ✅ |
| 3.4 | Yosh kategoriyalari: CRUD (admin) + jins bo'yicha ro'yxat | ✅ |
| 3.5 | Kiyim turlari: CRUD (admin) | ✅ |
| 3.6 | Ishlatilayotgan kategoriyani o'chirishni taqiqlash (409) | ✅ |
| 3.7 | Commit + push | ✅ |

## Bosqich 4 — Admin: mahsulotlar

| # | Qadam | Holat |
|---|---|---|
| 4.1 | `IFileStorage`: public (rasmlar) va private (lekalo fayllari) papkalar | ✅ |
| 4.2 | Rasm yuklash: format, hajm, WEBP thumbnail | ✅ |
| 4.3 | Product Create (4 til, fasllar, yosh, tur, narx, o'lchamlar) | ✅ |
| 4.4 | Product Update | ✅ |
| 4.5 | Product Delete (soft delete, bolalari bilan) | ✅ |
| 4.6 | Admin ro'yxat va detail (filtr, qidiruv, sahifalash) | ✅ |
| 4.7 | ProductImage: qo'shish, o'chirish, asosiy rasm, tartib | ✅ |
| 4.8 | ProductFile: yuklash, o'chirish, admin ko'rishi (private) | ✅ |
| 4.9 | Commit + push | ✅ |

## Bosqich 5 — Ochiq katalog

| # | Qadam | Holat |
|---|---|---|
| 5.1 | Ro'yxat: jins, yosh, fasl, tur, tekin/pullik, narx, qidiruv, saralash, sahifalash | ✅ |
| 5.2 | Detail (slug bo'yicha), ViewsCount atomik oshirish | ✅ |
| 5.3 | O'xshash mahsulotlar | ✅ |
| 5.4 | Bosh sahifa bloklari (yangi, mashhur, tekin) | ✅ |
| 5.5 | Commit + push | ✅ |

## Bosqich 6 — Xaridor funksiyalari

| # | Qadam | Holat |
|---|---|---|
| 6.1 | Sevimlilar | ✅ |
| 6.2 | Savatcha: qo'shish, o'chirish, ro'yxat, jami summa | ✅ |
| 6.3 | Tekin lekalo olish → `Purchase (Free)` | ✅ |
| 6.4 | Checkout → `Order (Pending)` | ✅ |
| 6.5 | Mening buyurtmalarim va xaridlarim | ✅ |
| 6.6 | Lekalo faylini yuklab olish (faqat `Purchase` bo'lsa) | ✅ |
| 6.7 | Profil: tahrirlash, parolni o'zgartirish | ✅ |
| 6.8 | Commit + push | ✅ |

## Bosqich 7 — Admin: buyurtma va foydalanuvchilar

| # | Qadam | Holat |
|---|---|---|
| 7.1 | Buyurtmalar ro'yxati, detail, status (`Paid` → `Purchase` yaratiladi) | ✅ |
| 7.2 | Qo'lda ruxsat berish (`Purchase (AdminGrant)`) | ✅ |
| 7.3 | Foydalanuvchilar (SuperAdmin): ro'yxat, rol, bloklash | ✅ |
| 7.4 | Dashboard statistikasi | ✅ |
| 7.5 | Commit + push | ✅ |

## Bosqich 8 — Backendni yakunlash

| # | Qadam | Holat |
|---|---|---|
| 8.1 | Integration testlar (xUnit + WebApplicationFactory) | ✅ |
| 8.2 | Swagger to'liq, README | ✅ |
| 8.3 | Commit + push | ✅ |

## Bosqich 9 — Sayt fronti (`corp_front`, mavjudini qayta ishlaymiz)

| # | Qadam | Holat |
|---|---|---|
| 9.1 | Brend: D&S logo, burgundy palitra | ⬜ |
| 9.2 | i18n: uz, uz-Cyrl, ru, en (interfeys matnlari + `Accept-Language`) | ⬜ |
| 9.3 | API client yangi backendga (yo'llar, Guid, xato formati, refresh cookie) | ⬜ |
| 9.4 | Login va ro'yxatdan o'tish (telefon) | ⬜ |
| 9.5 | Layout alifshop uslubida: header, qidiruv, katalog menyusi (jins → yosh) | ⬜ |
| 9.6 | Bosh sahifa: banner, bloklar | ⬜ |
| 9.7 | Katalog + filtrlar | ⬜ |
| 9.8 | Mahsulot sahifasi | ⬜ |
| 9.9 | Savatcha va checkout | ⬜ |
| 9.10 | Profil: xaridlar, yuklab olish, sevimlilar | ⬜ |
| 9.11 | Commit + push | ⬜ |

## Bosqich 10 — Admin fronti (`corp_admin`, mavjudini qayta ishlaymiz)

| # | Qadam | Holat |
|---|---|---|
| 10.1 | Brend (D&S, burgundy) | ⬜ |
| 10.2 | API client yangi backendga | ⬜ |
| 10.3 | Yosh kategoriyalari va kiyim turlari sahifalari | ⬜ |
| 10.4 | Mahsulot formasi (4 til, rasmlar, lekalo fayllari) | ⬜ |
| 10.5 | Buyurtmalar sahifasi | ⬜ |
| 10.6 | Foydalanuvchilar, dashboard | ⬜ |
| 10.7 | Commit + push | ⬜ |

## Bosqich 11 — To'lov (keyinroq)

| # | Qadam | Holat |
|---|---|---|
| 11.1 | `Payment` jadvali | ⬜ |
| 11.2 | Payme (Merchant API) | ⬜ |
| 11.3 | Click | ⬜ |
| 11.4 | Frontda checkout'ni to'lovga ulash | ⬜ |
| 11.5 | Commit + push | ⬜ |
