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
| Backend (API) | `dotnet test StoreAdmin.sln` | 18 | 18 | 0 | 0 | PASSED |
| Frontend (React + TypeScript) | `cd frontend && npm test` | 32 | 32 | 0 | 0 | PASSED |
| **Итого** | | **50** | **50** | **0** | **0** | **PASSED** |

---

## Backend

**Команда:** `dotnet test StoreAdmin.sln`  
**Результат:** `Пройден! : не пройдено 0, пройдено 18, пропущено 0, всего 18`  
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

### Интеграционные тесты (10)

- `ProductsApiTests.Get_Products_Without_Token_Returns_401`
- `ProductsApiTests.Get_Products_With_Token_Returns_200`
- `ProductsApiTests.Login_With_Valid_Credentials_Returns_Token`
- `PublicApiTests.Get_Public_Products_Without_Token_Returns_200`
- `PublicApiTests.Get_Public_Categories_Without_Token_Returns_200`
- `PublicApiTests.Get_Public_Product_Existing_Returns_200`
- `PublicApiTests.Get_Public_Product_Missing_Returns_404`
- `CheckoutApiTests.Checkout_Decreases_Stock_Exactly_By_Purchased_Quantity`
- `CheckoutApiTests.Checkout_When_Buying_All_Remaining_Sets_Stock_To_Zero`
- `CheckoutApiTests.Checkout_With_Insufficient_Stock_Returns_400_And_Keeps_Stock`

---

## Frontend

**Команда:** `cd frontend && npm test` (Vitest, 7 файлов)  
**Результат:** `Test Files 7 passed (7)`, `Tests 32 passed (32)`  
**Сырой лог:** [`test-results/frontend-tests.txt`](test-results/frontend-tests.txt)

| Файл | Тестов | Что проверяет |
|---|---:|---|
| `src/api/client.test.ts` | 7 | сборка query-параметров, заголовок `Authorization: Bearer`, ошибка `ApiError`, POST-запрос логина, хранение токена, POST `/api/public/checkout` |
| `src/utils/format.test.ts` | 4 | форматирование цены в рублях, подписи наличия на складе |
| `src/cart/CartContext.test.tsx` | 5 | добавление товаров, увеличение количества, лимит по остатку, изменение/удаление/очистка, итоги, сохранение и загрузка из `localStorage` |
| `src/components/ProductCard.test.tsx` | 5 | описание, характеристики, цена, остаток, кнопка «В корзину» (без открытия модалки), счётчик в корзине, изображение, оверлей «Нет в наличии» поверх фото и неактивная кнопка при остатке 0 |
| `src/pages/CartPage.test.tsx` | 5 | пустая корзина, изменение количества и удаление позиции, очистка корзины, успешное оформление заказа (POST `/api/public/checkout`, очистка корзины, сообщение), ошибка при нехватке остатка (корзина сохраняется) |
| `src/pages/CatalogPage.test.tsx` | 3 | загрузка категорий и товаров, описание/характеристики, кнопка «Войти», модалка товара, добавление в корзину с карточки, поиск и фильтр категории |
| `src/pages/AdminLoginPage.test.tsx` | 3 | валидация пустых полей, успешный вход → сохранение токена → редирект на `/swagger`, ошибка сервера при неверных данных |

---

## Ручная проверка в браузере

- `http://localhost:5080/` — витрина открывается без авторизации, товары и категории загружаются из БД.
- Карточки товаров: фото, краткое описание, 2 характеристики + «и ещё N…», цена, остаток, кнопка «В корзину».
- В шапке витрины — ссылка «Корзина» со счётчиком и кнопка «Войти».
- Добавление в корзину работает с карточки и из модального окна.
- Оформление заказа из корзины: положено 5 шт. «Ноутбук Dell XPS 13» → «Оформить заказ» → заказ создан (статус `Paid`, сумма 600 000 ₽), корзина очищена, остаток товара в БД стал 0.
- После покупки при возврате в каталог: фото товара на месте, поверх него — тёмный оверлей «Нет в наличии»; кнопка на карточке неактивна и подписана «Нет в наличии».
- Нехватка остатка при покупке: API возвращает `400 Bad Request` с сообщением, остаток не меняется, корзина на клиенте сохраняется.
- Вход (`admin / admin123`) → `/swagger` с автоматической авторизацией.

Скриншоты: `screenshots/frontend-storefront.png`, `screenshots/frontend-product-modal.png`, `screenshots/frontend-cart.png`, `screenshots/frontend-out-of-stock.png`, `screenshots/frontend-admin-login.png`, `screenshots/frontend-swagger-authorized.png`, `screenshots/swagger.png`, результаты тестов в консоли — `screenshots/console-backend-tests.png` и `screenshots/console-frontend-tests.png`.
