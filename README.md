# StoreAdmin — RESTful API панели администратора

Курсовая работа по ООП. ASP.NET Core Web API на слоистой архитектуре (4 проекта) для администрирования интернет-магазина. Аутентификация и авторизация через JWT.

## 🚀 Быстрый старт на любом компьютере (Windows)

Нужны только Windows и интернет. Скрипт сам поставит .NET 8 SDK и PostgreSQL 16, соберёт и запустит проект.

```powershell
# 1) скачай проект
git clone https://github.com/<твой-логин>/StoreAdmin.git
cd StoreAdmin

# 2) запусти скрипт автоустановки (от имени администратора)
powershell -ExecutionPolicy Bypass -File setup.ps1
```

После этого открой в браузере **http://localhost:5080/swagger**.

Если хочешь поставить всё вручную — см. раздел «Предварительные требования» ниже.

> Примечание: строка подключения к БД задана в `src/StoreAdmin.WebApi/appsettings.json` под `postgres`/`postgres` (порт 5432). Если у тебя другой пароль/порт — поменяй её там.

## Технологии
- .NET 8, ASP.NET Core Web API
- Entity Framework Core + PostgreSQL (Npgsql)
- JWT-аутентификация (Microsoft.AspNetCore.Authentication.JwtBearer)
- AutoMapper (маппинг Entity ↔ DTO)
- Swagger (Swashbuckle) — документация API
- xUnit + Moq + WebApplicationFactory — тесты

## Структура решения
| Проект | Назначение |
|---|---|
| `src/StoreAdmin.Data` | Модели сущностей БД (User, Category, Product, Order, OrderItem) |
| `src/StoreAdmin.Repositories` | Контекст БД, интерфейсы и реализации репозиториев, миграции |
| `src/StoreAdmin.Services` | DTO, интерфейсы и реализации сервисов, JWT, хеширование паролей |
| `src/StoreAdmin.WebApi` | Контроллеры, настройка JWT/Swagger/AutoMapper, запуск |
| `tests/StoreAdmin.Tests` | Модульные и интеграционные тесты |

## Предварительные требования
- .NET 8 SDK
- PostgreSQL 16 (порт 5432, пользователь `postgres`, пароль `postgres`)

## Запуск

1. Строка подключения задана в `src/StoreAdmin.WebApi/appsettings.json`:
   `Host=localhost;Port=5432;Database=storeadmin;Username=postgres;Password=postgres`
   (при необходимости поправьте под свою БД).

2. Запуск приложения (миграции и демо-данные применятся автоматически):
   ```
   dotnet run --project src/StoreAdmin.WebApi
   ```

3. Swagger: http://localhost:5080/swagger

4. Демо-учётки (создаются при первом запуске):
   - `admin` / `admin123` (роль Admin)
   - `manager` / `manager123` (роль Manager)

## Запуск тестов
```
dotnet test
```

## Как пользоваться API (Swagger)
1. Откройте `/swagger`, нажмите кнопку **Authorize**.
2. Выполните `POST /api/auth/login` с телом `{"username":"admin","password":"admin123"}`.
3. Вставьте полученный токен в поле авторизации (формат `Bearer <токен>`).
4. Выполняйте запросы к `/api/products`, `/api/categories`, `/api/orders`.

## Основные эндпоинты
| Метод | Маршрут | Доступ |
|---|---|---|
| POST | `/api/auth/login` | без токена |
| POST | `/api/auth/register` | без токена |
| GET/POST | `/api/products` | авторизация |
| GET/PUT/DELETE | `/api/products/{id}` | авторизация (DELETE — только Admin) |
| POST | `/api/products/{id}/image` | загрузка изображения |
| GET/POST | `/api/categories` | авторизация |
| GET/PUT/DELETE | `/api/categories/{id}` | авторизация |
| GET/POST | `/api/orders` | авторизация |
| PATCH/DELETE | `/api/orders/{id}` | авторизация |

Список товаров поддерживает пагинацию, поиск, фильтрацию и сортировку:
`GET /api/products?search=ноут&categoryId=1&minPrice=1000&maxPrice=100000&sortBy=price&descending=true&page=1&pageSize=10`
