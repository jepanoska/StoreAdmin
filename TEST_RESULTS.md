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
| Frontend (React + TypeScript) | `cd frontend && npm test` | 28 | 28 | 0 | 0 | PASSED |
| **Итого** | | **43** | **43** | **0** | **0** | **PASSED** |

---

## Backend

**Команда:** `dotnet test StoreAdmin.sln`  
**Результат:** `Пройден! : не пройдено 0, пройдено 15, пропущено 0, всего 15`  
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
- `PublicApiTests.Get_Public_Product_Existing_Returns_200` (проверяет `description` и `specifications`)
- `PublicApiTests.Get_Public_Product_Missing_Returns_404`

---

## Frontend

**Команда:** `cd frontend && npm test` (Vitest, 7 файлов)  
**Результат:** `Test Files 7 passed (7)`, `Tests 28 passed (28)`  
**Сырой лог:** [`test-results/frontend-tests.txt`](test-results/frontend-tests.txt)

| Файл | Тестов | Что проверяет |
|---|---:|---|
| `src/api/client.test.ts` | 6 | сборка query-параметров, заголовок `Authorization: Bearer`, ошибка `ApiError` с сообщением сервера, POST-запрос логина, хранение токена |
| `src/utils/format.test.ts` | 4 | форматирование цены в рублях, подписи наличия на складе |
| `src/cart/CartContext.test.tsx` | 5 | добавление товаров, увеличение количества, лимит по остатку, изменение/удаление/очистка, итоги, сохранение и загрузка из `localStorage` |
| `src/components/ProductCard.test.tsx` | 4 | описание, характеристики, цена, остаток, кнопка «В корзину» (без открытия модалки), счётчик в корзине, изображение |
| `src/pages/CartPage.test.tsx` | 3 | пустая корзина, изменение количества и удаление позиции, очистка корзины |
| `src/pages/CatalogPage.test.tsx` | 3 | загрузка категорий и товаров, описание/характеристики, кнопка «Войти», модалка товара, добавление в корзину с карточки, поиск и фильтр категории |
| `src/pages/AdminLoginPage.test.tsx` | 3 | валидация пустых полей, успешный вход → сохранение токена → редирект на `/swagger`, ошибка сервера при неверных данных |

---

## Ручная проверка в браузере

- `http://localhost:5080/` — витрина открывается без авторизации, товары и категории загружаются из БД.
- Карточки товаров содержат краткое описание, первые характеристики, цену, остаток и кнопку «В корзину».
- В шапке витрины — ссылка «Корзина» со счётчиком и кнопка «Войти».
- Клик по карточке открывает модальное окно с полным описанием, всеми характеристиками и кнопкой «В корзину».
- Добавление в корзину работает с карточки товара и из модального окна; счётчик и надпись «В корзине: N» обновляются.
- Страница корзины (`#/cart`): список товаров, изменение количества, удаление позиции, очистка корзины, итоговое количество и сумма.
- Вход (`admin / admin123`) → `POST /api/auth/login` → редирект на `/swagger`; JWT автоматически подставлен в Swagger UI.
- `GET /api/products` без токена возвращает `401 Unauthorized`.
- `GET /api/public/products`, `GET /api/public/categories` без токена возвращают `200 OK` и содержат поле `specifications`.

Скриншоты: `screenshots/frontend-storefront.png`, `screenshots/frontend-product-modal.png`, `screenshots/frontend-cart.png`, `screenshots/frontend-admin-login.png`, `screenshots/frontend-swagger-authorized.png`, сводка — `screenshots/tests-passed.png`.
