# StoreAdmin

RESTful API панели администратора интернет-магазина на базе ASP.NET Core Web API с клиентским веб-интерфейсом (витриной) на React + TypeScript. Решение построено по слоистой архитектуре и разделено на четыре независимых проекта: модели данных, репозитории, сервисы и веб-слой. Аутентификация и авторизация выполнены на основе JWT-токенов.

## Стек

| Область | Технология |
|---|---|
| Платформа | .NET 8 |
| Фреймворк API | ASP.NET Core Web API |
| Доступ к данным | Entity Framework Core (Npgsql) |
| База данных | PostgreSQL 16 |
| Аутентификация | JWT (Microsoft.AspNetCore.Authentication.JwtBearer) |
| Маппинг | AutoMapper |
| Документация API | Swagger / OpenAPI (Swashbuckle) |
| Frontend | React 18, TypeScript, Vite |
| Тестирование backend | xUnit, Moq, WebApplicationFactory |
| Тестирование frontend | Vitest, React Testing Library, jsdom |

## Архитектура решения

| Проект / папка | Назначение |
|---|---|
| `src/StoreAdmin.Data` | Модели сущностей (User, Category, Product, Order, OrderItem) |
| `src/StoreAdmin.Repositories` | Контекст БД, интерфейсы и реализации репозиториев, миграции |
| `src/StoreAdmin.Services` | DTO с валидацией, интерфейсы и реализации сервисов, JWT, хеширование паролей |
| `src/StoreAdmin.WebApi` | Контроллеры, настройка JWT, Swagger, AutoMapper, раздача статики |
| `frontend` | Исходники клиентского интерфейса (React + TypeScript + Vite) |
| `tests/StoreAdmin.Tests` | Модульные и интеграционные тесты backend |

Зависимости backend-проектов направлены строго в одну сторону: `WebApi → Services → Repositories → Data`, что исключает циклические ссылки и упрощает сопровождение.

## Возможности

**Backend**

- Полный CRUD по сущностям (категории, товары, заказы).
- Публичное оформление заказа из корзины (`POST /api/public/checkout`): создаёт заказ и уменьшает остаток товаров на купленное количество; при нехватке остатка возвращает 400.
- Пагинация, поиск, фильтрация и сортировка списка товаров.
- Загрузка изображений товаров (файл сохраняется на диск, в БД хранится путь).
- JWT-аутентификация; административные маршруты защищены, удаление доступно только роли `Admin`.
- Хеширование паролей PBKDF2.
- Логирование в сервисах через `ILogger<T>`.
- Документация Swagger с поддержкой Bearer-авторизации.

**Frontend**

- Витрина магазина (доступна без авторизации): каталог товаров карточками, фильтр по категориям, поиск, сортировка, пагинация, модальное окно товара.
- Компактные карточки товаров: фото, краткое описание, ключевые характеристики (поле `Specifications`), цена, остаток и кнопка «В корзину».
- Фото демо-товаров хранятся в репозитории: `src/StoreAdmin.WebApi/wwwroot/images/products/`.
- Корзина: добавление товара из карточки и из модального окна, счётчик в шапке, страница корзины (`#/cart`) с изменением количества, удалением позиций, очисткой и подсчётом итогов; состояние сохраняется в `localStorage`.
- Покупка из корзины («Оформить заказ»): вызывает `POST /api/public/checkout`; после успешной покупки корзина очищается, остаток товара на витрине уменьшается на купленное количество. Если товар выкуплен полностью (остаток 0), поверх фото в карточке отображается надпись «Нет в наличии», а кнопка «В корзину» становится неактивной с текстом «Нет в наличии».
- Кнопка «Войти» на витрине открывает страницу входа: логин и пароль передаются в `POST /api/auth/login`, полученный JWT сохраняется и выполняется переход в Swagger UI (`/swagger`).
- Автоматическая авторизация в Swagger UI: скрипт `swagger-auth.js` берёт токен из `localStorage` и подставляет его в Authorize — админские эндпоинты сразу доступны.
- Адаптивная вёрстка, русскоязычный интерфейс.

## Структура frontend

```
frontend/
├── package.json
├── vite.config.ts
├── tsconfig.json
├── index.html
├── public/swagger-auth.js
├── scripts/copy-to-wwwroot.mjs
└── src/
    ├── main.tsx, App.tsx, styles.css, browser.ts
    ├── api/client.ts, api/types.ts
    ├── cart/CartContext.tsx
    ├── components/ (Header, ProductCard, ProductModal, Pagination)
    ├── pages/ (CatalogPage, CartPage, AdminLoginPage)
    ├── utils/format.ts
    └── тесты (*.test.ts, *.test.tsx)
```

Собранная статика фронтенда находится в `src/StoreAdmin.WebApi/wwwroot` и хранится в репозитории, поэтому для запуска на другом компьютере Node.js не требуется. Node.js нужен только для пересборки фронтенда.

## Требования

- .NET 8 SDK
- PostgreSQL 16 (порт 5432, пользователь `postgres`, пароль `postgres`)
- Node.js 18+ — только для разработки/пересборки frontend (не требуется для запуска)

## Установка и запуск

### Быстрая установка (Windows)

Скрипт `setup.ps1` устанавливает .NET 8 SDK и PostgreSQL 16 (если отсутствуют), собирает и запускает приложение.

```powershell
git clone https://github.com/jepanoska/StoreAdmin.git
cd StoreAdmin
powershell -ExecutionPolicy Bypass -File setup.ps1
```

После запуска:

- витрина магазина — `http://localhost:5080/`
- корзина — ссылка «Корзина» в шапке (`http://localhost:5080/#/cart`)
- вход — кнопка «Войти» на витрине (`http://localhost:5080/#/admin`)
- Swagger UI (консоль администратора) — `http://localhost:5080/swagger`

Миграции и демонстрационные данные применяются автоматически при первом запуске.

Демонстрационные учётные записи (создаются при первом запуске):

| Логин | Пароль | Роль |
|---|---|---|
| `admin` | `admin123` | Admin |
| `manager` | `manager123` | Manager |

### Ручной запуск

1. Укажите строку подключения в `src/StoreAdmin.WebApi/appsettings.json` (по умолчанию — `postgres`/`postgres`).
2. Выполните:

```powershell
dotnet run --project src/StoreAdmin.WebApi
```

### Разработка frontend

```powershell
cd frontend
npm install
npm run dev      # dev-сервер Vite с прокси /api и /images на localhost:5080
npm run build    # сборка и копирование в src/StoreAdmin.WebApi/wwwroot
```

## Тестирование

### Backend (18 тестов: 8 модульных + 10 интеграционных)

```powershell
dotnet test
```

### Frontend (32 теста: 7 файлов, Vitest + Testing Library)

```powershell
cd frontend
npm test
```

Результаты последнего прогона: [`TEST_RESULTS.md`](TEST_RESULTS.md) (сырые логи — в `test-results/`). Скриншоты интерфейса и консольные результаты тестов — в `screenshots/`.

## Отчёты

- `Отчёт_API_StoreAdmin.docx` — отчёт по серверной части (RESTful API, ASP.NET Core, PostgreSQL).
- `Отчёт_Клиентский_интерфейс_StoreAdmin.docx` — отчёт по клиентскому интерфейсу (React + TypeScript).

## Аутентификация

1. `POST /api/auth/login` с телом `{"username":"admin","password":"admin123"}` возвращает JWT-токен.
2. Передайте токен в заголовке `Authorization: Bearer <token>`.
3. Запросы к административным маршрутам без токена возвращают `401 Unauthorized`.

В веб-интерфейсе вход выполняется по кнопке «Войти» на витрине: после успешного логина токен сохраняется и происходит переход в Swagger UI с автоматической авторизацией.

## API

### Публичные маршруты (без токена)

| Метод | Маршрут | Описание |
|---|---|---|
| GET | `/api/public/products` | каталог товаров (поиск, категория, цена, сортировка, пагинация) |
| GET | `/api/public/products/{id}` | карточка товара |
| GET | `/api/public/categories` | список категорий |
| POST | `/api/public/checkout` | оформление заказа из корзины (создаёт заказ, уменьшает остатки) |

Модель товара (`ProductDto`) содержит поля `description` (краткое описание) и `specifications` (характеристики: строки формата «Ключ: значение», разделённые `\n`). Поле добавлено миграцией `AddProductSpecifications`.

Запрос покупки:

```json
POST /api/public/checkout
{ "items": [ { "productId": 1, "quantity": 2 } ] }
```

Заказ создаётся для служебного пользователя `customer` (создаётся сидером), статус — `Paid`. Если товара на складе меньше запрошенного количества, возвращается `400 Bad Request` с сообщением, остатки не изменяются.

### Административные маршруты (требуется JWT)

| Метод | Маршрут | Доступ |
|---|---|---|
| POST | `/api/auth/login` | анонимный |
| POST | `/api/auth/register` | анонимный |
| GET / POST | `/api/products` | авторизация |
| GET / PUT / DELETE | `/api/products/{id}` | авторизация (DELETE — только Admin) |
| POST | `/api/products/{id}/image` | авторизация |
| GET / POST | `/api/categories` | авторизация |
| GET / PUT / DELETE | `/api/categories/{id}` | авторизация |
| GET / POST | `/api/orders` | авторизация |
| PATCH / DELETE | `/api/orders/{id}` | авторизация |

Список товаров поддерживает параметры запроса:

```
GET /api/public/products?search=ноут&categoryId=1&minPrice=1000&maxPrice=100000&sortBy=price&descending=true&page=1&pageSize=10
```

| Параметр | Описание |
|---|---|
| `search` | полнотекстовый поиск по названию и описанию |
| `categoryId` | фильтр по категории |
| `minPrice`, `maxPrice` | фильтр по цене |
| `sortBy` | поле сортировки (`id`, `name`, `price`, `stock`) |
| `descending` | направление сортировки |
| `page`, `pageSize` | пагинация |
