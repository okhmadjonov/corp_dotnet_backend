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

## Admin: lekalolar — `/admin/products` (SuperAdmin, Operator)

| Metod | Yo'l | Tavsif |
|---|---|---|
| GET | `/admin/products` | `?search=&genderId=&ageCategoryId=&clothingTypeId=&seasonId=&isActive=&price=free\|paid&missingLanguage=ru&sort=new\|old\|popular\|cheap\|expensive\|name&page=&size=` → `Paged<AdminProductListItem>` |
| GET | `/admin/products/{id}` | `AdminProduct` |
| POST | `/admin/products` | `ProductInput` → 201 `AdminProduct` |
| PUT | `/admin/products/{id}` | `ProductInput` → `AdminProduct` |
| DELETE | `/admin/products/{id}` | 204 (soft delete; savatcha va sevimlilardan chiqadi; sotib olganlar yuklab olishda davom etadi) |
| POST | `/admin/products/{id}/images` | multipart, maydon `files` (bir nechta). JPG/PNG/WEBP, har biri ≤ 10 MB, jami ≤ 4 ta → `ProductImage[]` |
| PUT | `/admin/products/{id}/images/{imageId}/main` | asosiy rasm → `ProductImage[]` |
| PUT | `/admin/products/{id}/images/order` | `{ imageIds: [...] }` (hammasi) → `ProductImage[]` |
| DELETE | `/admin/products/{id}/images/{imageId}` | → `ProductImage[]` (asosiysi o'chsa keyingisi asosiy) |
| POST | `/admin/products/{id}/files` | multipart `files`. PDF/JPG/PNG/WEBP (tur ichki baytlardan aniqlanadi), har biri ≤ 50 MB, ≤ 20 ta → `ProductFile[]` |
| GET | `/admin/products/{id}/files/{fileId}` | faylni yuklab olish |
| DELETE | `/admin/products/{id}/files/{fileId}` | → `ProductFile[]` |

```
ProductInput = { slug?, name: {4 til, uz majburiy}, description?: {4 til}, price (0 = tekin), sizeRange?,
                 ageCategoryId, clothingTypeId, seasonIds: [≥1], isActive }
AdminProduct = { id, slug, name, description, price, isFree, sizeRange, isActive, viewsCount,
                 genderId, ageCategoryId, clothingTypeId, seasonIds, images: ProductImage[], files: ProductFile[],
                 missingLanguages: ["ru", ...], purchasesCount, createdAt, updatedAt }
AdminProductListItem = { id, slug, name, price, isFree, sizeRange, isActive, viewsCount, genderId, ageCategoryId, clothingTypeId,
                 gender, ageCategory, clothingType,
                 thumbnailUrl, imagesCount, filesCount, purchasesCount, missingLanguages, createdAt }
ProductImage = { id, url, thumbnailUrl, isMain, sortOrder }      // url: "/static/products/.../x.webp"
ProductFile  = { id, originalName, fileType: "Pdf"|"Image", contentType, sizeBytes, sortOrder, createdAt }
```

- Slug bo'sh bo'lsa `en` (yo'q bo'lsa `uz`) nomdan yasaladi, band bo'lsa `-2`, `-3` qo'shiladi; qo'lda berilgan slug band bo'lsa 409.
- Rasmlar WEBP ga o'giriladi: katta (≤ 1600 px) va thumbnail (≤ 400 px). URL'lar backend manziliga nisbiy: `http://localhost:8001/static/...`.
- Lekalo fayllari ochiq papkada emas (`Storage:PrivatePath`) — faqat API orqali beriladi.

## Katalog (ochiq) — `/products`

Token yuborilsa kartochkalarda `isFavorite`, `inCart`, `isPurchased` to'ldiriladi (aks holda `false`).
Faqat faol lekalolar ko'rinadi (yosh kategoriyasi va kiyim turi ham faol bo'lishi kerak).

| Metod | Yo'l | Tavsif |
|---|---|---|
| GET | `/products` | `?gender=female&ageCategoryId=&season=winter,autumn&type=dress,coat&price=free\|paid&minPrice=&maxPrice=&search=&sort=new\|popular\|cheap\|expensive&page=&size=` → `Paged<ProductCard>` |
| GET | `/products/home?limit=8` | `{ newest: ProductCard[], popular: ProductCard[], free: ProductCard[] }` |
| GET | `/products/{slug}?view=true` | `ProductDetail` (`viewsCount` +1; `view=false` — oshirmaydi); topilmasa 404 |
| GET | `/products/{slug}/similar?limit=8` | `ProductCard[]` (shu yosh + shu tur birinchi) |

```
ProductCard = { id, slug, name, price, isFree, sizeRange, imageUrl, thumbnailUrl,
                gender: { id, key, name }, ageCategory: { id, genderId, name, minAgeMonths, maxAgeMonths },
                clothingType: { id, slug, name }, seasons: [{ id, key, name }],
                viewsCount, isNew, isFavorite, inCart, isPurchased, createdAt }
ProductDetail = ProductCard + { description, images: [{ url, thumbnailUrl, isMain }],
                files: [{ id, originalName, fileType, sizeBytes }] }   // yuklab olish: GET /downloads/{id} (xarid kerak)
```
`home`, `new`, `popular`, `free`, `search` slug sifatida band.

## Xaridor (kirgan foydalanuvchi)

| Metod | Yo'l | Tavsif |
|---|---|---|
| GET | `/favorites` | `ProductCard[]` |
| POST | `/favorites/{productId}` | 204 (takroriy — xato emas) |
| DELETE | `/favorites/{productId}` | 204 |
| GET | `/cart` | `Cart = { items: ProductCard[], count, total }` |
| POST | `/cart/{productId}` | `Cart`. Tekin lekalo → 400, allaqachon olingan → 409 |
| DELETE | `/cart/{productId}` | `Cart` |
| DELETE | `/cart` | `Cart` (bo'sh) |
| POST | `/purchases/free/{productId}` | tekin lekaloni olish → `MyPurchase` (pullik → 400) |
| GET | `/purchases` | `MyPurchase[]` — mening lekalolarim |
| GET | `/downloads/{fileId}` | faylni yuklab olish; xarid qilinmagan → 403 (lekalo keyin o'chirilgan bo'lsa ham ishlaydi) |
| POST | `/orders/checkout` | savatchadan buyurtma → 201 `Order` (`Pending`), savatcha tozalanadi; bo'sh savatcha → 400 |
| GET | `/orders?page=&size=` | `Paged<Order>` |
| GET | `/orders/{id}` | `Order` (boshqaniki → 404) |
| POST | `/orders/{id}/cancel` | faqat `Pending` → `Order`; aks holda 409 |

```
MyPurchase = { productId, slug (saytda bo'lmasa null), name, thumbnailUrl, source: "Free"|"Order"|"AdminGrant",
               orderId, purchasedAt, files: [{ id, originalName, fileType, sizeBytes, downloadUrl }] }
Order = { id, number, status: "Pending"|"Paid"|"Cancelled"|"Failed", totalAmount, itemsCount,
          items: [{ productId, slug, productName, price, thumbnailUrl }], createdAt, paidAt, cancelledAt }
```
Savatchada faqat hozir ham sotib olsa bo'ladiganlari ko'rinadi (faol, pullik, olinmagan).
To'lov (Payme/Click) keyinroq; hozircha admin buyurtmani qo'lda "to'langan" qiladi.
Profil: `GET/PUT /auth/me`, `POST /auth/change-password` (Auth bo'limida).

## Admin: buyurtmalar, xaridlar, foydalanuvchilar, dashboard

| Metod | Yo'l | Kim | Tavsif |
|---|---|---|---|
| GET | `/admin/orders` | Admin | `?status=Pending&search=(raqam\|telefon\|ism)&userId=&from=&to=&page=&size=` → `Paged<AdminOrder>` |
| GET | `/admin/orders/counts` | Admin | `{ all, pending, paid, cancelled, failed }` |
| GET | `/admin/orders/{id}` | Admin | `AdminOrder` |
| POST | `/admin/orders/{id}/mark-paid` | Admin | faqat `Pending` → `Paid`; har qator uchun `Purchase (Order)`; aks holda 409 |
| POST | `/admin/orders/{id}/cancel` | Admin | faqat `Pending` → `Cancelled` |
| GET | `/admin/purchases` | Admin | `?userId=&productId=&source=Free\|Order\|AdminGrant&search=&page=&size=` → `Paged<AdminPurchase>` |
| POST | `/admin/purchases` | Admin | `{ userId, productId }` → 201 `AdminPurchase` (`AdminGrant`); bor bo'lsa 409 |
| DELETE | `/admin/purchases/{id}` | Admin | 204; faqat `AdminGrant` (boshqasi 409) |
| GET | `/admin/users` | Admin | `?search=&role=SuperAdmin\|Operator\|Customer&isActive=&page=&size=` → `Paged<AdminUser>` |
| GET | `/admin/users/{id}` | Admin | `AdminUser` |
| POST | `/admin/users` | SuperAdmin | `{ phoneNumber, fullName, password, role }` → 201 |
| PUT | `/admin/users/{id}` | SuperAdmin | `{ fullName, role, isActive }`; o'zini bloklash / rolini o'zgartirish → 403; bloklansa sessiyalari yopiladi |
| POST | `/admin/users/{id}/reset-password` | SuperAdmin | `{ newPassword }` → 204 (sessiyalar yopiladi) |
| GET | `/admin/dashboard` | Admin | `Dashboard` |

```
AdminOrder = Order + { user: { id, phoneNumber, fullName }, confirmedBy: { id, phoneNumber, fullName } | null }
AdminPurchase = { id, user, productId, productName, slug, productDeleted, thumbnailUrl, source, orderId, orderNumber, grantedBy, createdAt }
AdminUser = { id, phoneNumber, fullName, role, isActive, preferredLanguage, ordersCount, purchasesCount, lastLoginAt, createdAt }
Dashboard = { products: { total, active, free, withoutFiles }, users: { customers, newLast30Days, blocked },
              orders: { pending, paidLast30Days, revenueLast30Days, revenueTotal },
              purchases: { total, free, last30Days }, salesByDay: [{ date, orders, revenue }] (30 kun),
              topProducts: [{ id, slug, name, purchasesCount, viewsCount }], recentOrders: AdminOrder[] }
```
