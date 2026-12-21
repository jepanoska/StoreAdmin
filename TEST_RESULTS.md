# Результаты тестирования StoreAdmin

**Дата прогона:** 21.12.2026  
**Платформа:** Windows (PowerShell 5.1)

## Окружение

| Компонент | Версия |
|---|---|
| .NET SDK | 8.0.428 |
| Node.js | 26.13.0 |
| npm | 11.20.0 |
| PostgreSQL | 16.16 |
| Backend-тесты | xUnit, Moq, WebApplicationFactory |
| Frontend-тесты | Vitest 2.1.9, Testing Library, jsdom |

## Сводка

| Часть | Команда | Всего | Пройдено | Провалено | Пропущено | Итог |
|---|---|---:|---:|---:|---:|---|
| Backend (API) | `dotnet test StoreAdmin.sln` | 15 | 15 | 0 | 0 | PASSED |
| Frontend (React + TypeScript) | `cd frontend && npm test` | 17 | 17 | 0 | 0 | PASSED |
| **Итого** | | **32** | **32** | **0** | **0** | **PASSED** |

---

## Backend

**Команда:** `dotnet test StoreAdmin.sln`  
**Результат:** `Пройден! : не пройдено 0, пройдено 15, пропущено 0, всего 15` (≈ 0.9 с)  
**Сырой лог:** [`test-results/backend-tests.txt`](test-results/backend-tests.txt)

### Модульные тесты (8)

- `ProductDtoValidationTests.Invalid_DTO_Returns_ValidationErrors`
- `ProductDtoValidationTests.Valid_DTO_Passes_Validation`
- `ProductServiceTests.GetById_Returns_Dto_When_Product_Exists`
- `ProductServiceTests.Delete_Returns_False_When_Not_Found`
- `ProductServiceTests.Create_Calls_Repository_And_Returns_Dto`
- `AuthServiceTests.Login_Returns_Token_When_Credentials_Valid`
- `AuthServiceTests.Login_Returns_Null_When_Password_Wrong`
- `CategoryServiceTests.Delete_Category_With_Products_Throws`

### Интеграционные тесты (7)

- `ProductsApiTests.Get_Products_Without_Token_Returns_401`
- `ProductsApiTests.Get_Products_With_Token_Returns_200`
- `ProductsApiTests.Login_With_Valid_Credentials_Returns_Token`
- `PublicApiTests.Get_Public_Products_Without_Token_Returns_200`
- `PublicApiTests.Get_Public_Categories_Without_Token_Returns_200`
- `PublicApiTests.Get_Public_Product_Existing_Returns_200`
- `PublicApiTests.Get_Public_Product_Missing_Returns_404`

---

## Frontend

**Команда:** `cd frontend && npm test` (Vitest, 5 файлов)  
**Результат:** `Test Files 5 passed (5)`, `Tests 17 passed (17)` (≈ 3.3 с)  
**Сырой лог:** [`test-results/frontend-tests.txt`](test-results/frontend-tests.txt)

| Файл | Тестов | Что проверяет |
|---|---:|---|
| `src/api/client.test.ts` | 6 | сборка query-параметров, заголовок `Authorization: Bearer`, ошибка `ApiError` с сообщением сервера, POST-запрос логина, хранение токена |
| `src/utils/format.test.ts` | 4 | форматирование цены в рублях, подписи наличия на складе |
| `src/components/ProductCard.test.tsx` | 2 | отображение названия/категории/цены/остатка, вывод изображения по `imagePath` |
| `src/pages/CatalogPage.test.tsx` | 2 | загрузка категорий и товаров, открытие карточки товара, передача поиска и фильтра категории в API |
| `src/pages/AdminLoginPage.test.tsx` | 3 | валидация пустых полей, успешный вход → сохранение токена → редирект на `/swagger`, ошибка сервера при неверных данных |

---

## Ручная проверка в браузере

- `http://localhost:5080/` — витрина открывается без авторизации, товары и категории загружаются из БД.
- Фильтр по категориям, поиск, сортировка и пагинация передают параметры в `/api/public/products`.
- Клик по карточке товара открывает модальное окно с описанием, ценой и остатком.
- Вход в админку (`admin / admin123`) → `POST /api/auth/login` → редирект на `/swagger`; JWT автоматически подставлен в Swagger UI (замки у эндпоинтов закрыты).
- `GET /api/products` без токена возвращает `401 Unauthorized`.
- `GET /api/public/products`, `GET /api/public/categories` без токена возвращают `200 OK`.

Скриншоты: `screenshots/frontend-storefront.png`, `screenshots/frontend-product-modal.png`, `screenshots/frontend-admin-login.png`, `screenshots/frontend-swagger-authorized.png`, сводка — `screenshots/tests-passed.png`.
