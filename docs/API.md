# D&S API (v1)

Bazaviy manzil: `http://localhost:8001/api/v1`. Swagger: `http://localhost:8001/swagger`.

## Umumiy qoidalar

- JSON `camelCase`, enum'lar satr (`"Pending"`, `"AdminGrant"`), id'lar Guid, sanalar UTC (ISO 8601).
- **Til**: `Accept-Language: uz | uz-Cyrl | ru | en` (topilmasa `uz`). Ochiq endpoint'lar nomlarni shu tilda qaytaradi.
  Admin endpoint'lari 4 tilni birdan qaytaradi va qabul qiladi: `{ "uz": "...", "uz-Cyrl": "...", "ru": "...", "en": "..." }`.
- **Auth**: `Authorization: Bearer <accessToken>`. Admin panel har so'rovda `X-App: admin` yuboradi.
  Refresh token httpOnly cookie'da (`ds_rt_site` / `ds_rt_admin`); frontda `credentials: "include"` (axios: `withCredentials: true`).
- **Sahifalash**: `?page=1&size=20` (size ≤ 100) → `{ items, total, page, size }`.
- **Xato formati**: `{ "status": 400, "error": "Xabar", "errors": { "phoneNumber": ["..."] } }`
  (`errors` faqat validatsiyada). Kodlar: 400, 401 (kirilmagan / sessiya tugagan), 403, 404, 409.

## Auth — `/auth`

| Metod | Yo'l | Kim | Tavsif |
|---|---|---|---|
| POST | `/auth/register` | hamma | `{ phoneNumber, password, fullName, preferredLanguage? }` → `AuthResult` |
| POST | `/auth/login` | hamma | `{ phoneNumber, password }` (+ `X-App: admin` admin panel uchun) → `AuthResult` |
| POST | `/auth/refresh` | cookie | yangi `AuthResult`, cookie almashadi (rotation) |
| POST | `/auth/logout` | cookie | 204 |
| GET | `/auth/me` | kirgan | `CurrentUser` |
| PUT | `/auth/me` | kirgan | `{ fullName, preferredLanguage? }` → `CurrentUser` |
| POST | `/auth/change-password` | kirgan | `{ currentPassword, newPassword }` → 204 (boshqa qurilmalar chiqarib yuboriladi) |

`AuthResult = { accessToken, accessTokenExpiresAt, user: CurrentUser }`,
`CurrentUser = { id, phoneNumber, fullName, role, roles[], isActive, preferredLanguage, createdAt }`.

Front oqimi: sahifa ochilganda `POST /auth/refresh` → token xotirada; 401 kelsa bir marta refresh qilib so'rovni takrorlash.

## Ma'lumotnomalar (ochiq)

| Metod | Yo'l | Javob |
|---|---|---|
| GET | `/languages` | `[{ code, name, isDefault }]` |
| GET | `/genders` | `[{ id, key, name, ageCategories: AgeCategory[] }]` — `key`: `male` / `female` / `kids` |
| GET | `/seasons` | `[{ id, key, name }]` — `key`: `winter` / `spring` / `summer` / `autumn` |
| GET | `/age-categories?genderId=` | `AgeCategory[]` (faqat faollari) |
| GET | `/clothing-types` | `[{ id, slug, name }]` (faqat faollari) |

`AgeCategory = { id, genderId, name, minAgeMonths, maxAgeMonths }` (yosh **oylarda**; `null` — chegara yo'q).

## Admin: ma'lumotnomalar — `/admin/...` (SuperAdmin, Operator)

| Metod | Yo'l | Tavsif |
|---|---|---|
| GET | `/admin/genders`, `/admin/seasons` | `[{ id, key, name: {4 til}, sortOrder }]` (o'zgarmas) |
| GET | `/admin/age-categories?genderId=` | `AdminAgeCategory[]` (nofaollari ham) |
| GET | `/admin/age-categories/{id}` | `AdminAgeCategory` |
| POST | `/admin/age-categories` | `{ genderId, name: {4 til}, minAgeMonths?, maxAgeMonths?, sortOrder, isActive }` → 201 |
| PUT | `/admin/age-categories/{id}` | xuddi shu; lekalolari bor bo'lsa jinsini o'zgartirish → 409 |
| DELETE | `/admin/age-categories/{id}` | 204; lekalolar bog'langan bo'lsa 409 |
| GET | `/admin/clothing-types` | `AdminClothingType[]` |
| GET | `/admin/clothing-types/{id}` | `AdminClothingType` |
| POST | `/admin/clothing-types` | `{ slug?, name: {4 til}, sortOrder, isActive }` → 201; slug bo'sh bo'lsa `en` (yo'q bo'lsa `uz`) nomdan yasaladi; band bo'lsa 409 |
| PUT | `/admin/clothing-types/{id}` | xuddi shu |
| DELETE | `/admin/clothing-types/{id}` | 204; lekalolar bog'langan bo'lsa 409 |

`AdminAgeCategory = { id, genderId, name: {4 til}, minAgeMonths, maxAgeMonths, sortOrder, isActive, productsCount, createdAt }`,
`AdminClothingType = { id, slug, name: {4 til}, sortOrder, isActive, productsCount, createdAt }`.
`name` da `uz` majburiy; bo'sh yuborilgan til tarjimasi o'chiriladi (javobda `""`, saytda o'zbekchasi ko'rinadi).
Bo'sh bazada seed standart yosh kategoriyalari (12 ta) va kiyim turlarini (12 ta) qo'shadi.
