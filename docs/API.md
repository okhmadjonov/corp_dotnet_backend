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
