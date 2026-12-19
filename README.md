# StoreAdmin

RESTful API панели администратора интернет-магазина на базе ASP.NET Core Web API. Решение построено по слоистой архитектуре и разделено на четыре независимых проекта: модели данных, репозитории, сервисы и веб-слой. Аутентификация и авторизация выполнены на основе JWT-токенов.

## Стек

| Область | Технология |
|---|---|
| Платформа | .NET 8 |
| Фреймворк | ASP.NET Core Web API |
| Доступ к данным | Entity Framework Core (Npgsql) |
| База данных | PostgreSQL 16 |
| Аутентификация | JWT (Microsoft.AspNetCore.Authentication.JwtBearer) |
| Маппинг | AutoMapper |
| Документация | Swagger / OpenAPI (Swashbuckle) |
| Тестирование | xUnit, Moq, WebApplicationFactory |

## Архитектура решения

| Проект | Назначение |
|---|---|
| `src/StoreAdmin.Data` | Модели сущностей (User, Category, Product, Order, OrderItem) |
| `src/StoreAdmin.Repositories` | Контекст БД, интерфейсы и реализации репозиториев, миграции |
| `src/StoreAdmin.Services` | DTO с валидацией, интерфейсы и реализации сервисов, JWT, хеширование паролей |
| `src/StoreAdmin.WebApi` | Контроллеры, настройка JWT, Swagger, AutoMapper |
| `tests/StoreAdmin.Tests` | Модульные и интеграционные тесты |

Зависимости направлены строго в одну сторону: `WebApi → Services → Repositories → Data`, что исключает циклические ссылки и упрощает сопровождение.

## Возможности

- Полный CRUD по сущностям (категории, товары, заказы).
- Пагинация, поиск, фильтрация и сортировка списка товаров.
- Загрузка изображений товаров (файл сохраняется на диск, в БД хранится путь).
- JWT-аутентификация; все маршруты защищены, удаление доступно только роли `Admin`.
- Хеширование паролей PBKDF2.
- Логирование в сервисах через `ILogger<T>`.
- Документация Swagger с поддержкой Bearer-авторизации.
- Модульные (Moq) и интеграционные (WebApplicationFactory) тесты.

## Требования

- .NET 8 SDK
- PostgreSQL 16 (порт 5432, пользователь `postgres`, пароль `postgres`)

## Установка и запуск

### Быстрая установка (Windows)

Скрипт `setup.ps1` устанавливает .NET 8 SDK и PostgreSQL 16 (если отсутствуют), собирает и запускает приложение.

```powershell
git clone https://github.com/jepanoska/StoreAdmin.git
cd StoreAdmin
powershell -ExecutionPolicy Bypass -File setup.ps1
```

После запуска API доступно по адресу `http://localhost:5080/swagger`.

### Ручной запуск

1. Укажите строку подключения в `src/StoreAdmin.WebApi/appsettings.json` (по умолчанию — `postgres`/`postgres`).
2. Выполните:

```powershell
dotnet run --project src/StoreAdmin.WebApi
```

Миграции и демонстрационные данные применяются автоматически при первом запуске.

Демонстрационные учётные записи (создаются при первом запуске):

| Логин | Пароль | Роль |
|---|---|---|
| `admin` | `admin123` | Admin |
| `manager` | `manager123` | Manager |

## Тестирование

```powershell
dotnet test
```

## Аутентификация

1. `POST /api/auth/login` с телом `{"username":"admin","password":"admin123"}` возвращает JWT-токен.
2. Передайте токен в заголовке `Authorization: Bearer <token>`.
3. Запросы без токена возвращают `401 Unauthorized`.

## API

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
GET /api/products?search=ноут&categoryId=1&minPrice=1000&maxPrice=100000&sortBy=price&descending=true&page=1&pageSize=10
```

| Параметр | Описание |
|---|---|
| `search` | полнотекстовый поиск по названию и описанию |
| `categoryId` | фильтр по категории |
| `minPrice`, `maxPrice` | фильтр по цене |
| `sortBy` | поле сортировки (`id`, `name`, `price`, `stock`) |
| `descending` | направление сортировки |
| `page`, `pageSize` | пагинация |
