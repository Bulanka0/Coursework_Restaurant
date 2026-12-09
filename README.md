# Система бронирования столиков ресторана
**Курсовая работа по дисциплине:** Технологии программирования

**Выполнила:** студент группы 210 Кадетова А.С.

---

## О проекте

Бэкенд-приложение для бронирования столиков в ресторане.

В системе один пользователь — **клиент**. Администратора нет: бронь подтверждается автоматически в момент создания. Каждый столик хранит собственное окно бронирования (`bookable_from`–`bookable_to`), поэтому разные столики могут быть доступны в разное время.

**Клиент** может:
- Просматривать доступные столики
- Создать бронь (сразу получает статус `Confirmed`)
- Отменить бронь
- Перенести бронь на другое время или другой столик

**Система** автоматически:
- Подтверждает созданную бронь
- Аннулирует бронь (`Expired`), если клиент не пришёл в течение 15 минут после начала

---

## Диаграмма вариантов использования (Use Case)

![Use Case диаграмма](docs/usecase.png)

---

## ER-диаграмма базы данных

![ER диаграмма](docs/er.png)

### Таблицы

| Таблица | Описание |
|---|---|
| `clients` | Клиенты (id, name, phone) |
| `tables` | Столики (id, number, seats, is_available, bookable_from, bookable_to) |
| `reservations` | Брони (id, client_id, table_id, start_time, end_time, guests_count, status) |

### Связи

- `clients` 1 — N `reservations` — один клиент может иметь несколько броней
- `tables` 1 — N `reservations` — у одного столика может быть несколько броней

### Статусы брони

| Статус | Описание |
|---|---|
| `Confirmed` | Бронь создана и автоматически подтверждена |
| `Cancelled` | Бронь отменена клиентом |
| `Expired` | Клиент не пришёл в течение 15 минут после начала брони |

---

## Слои приложения

| Слой | Проекты | Назначение |
|---|---|---|
| Domain | `Restaurant.Domain`, `Restaurant.ValueObjects`, `Restaurant.Domain.Services`, `Restaurant.Domain.Repositories.Abstractions` | Сущности, value objects, бизнес-правила и интерфейсы репозиториев |
| Application | `Restaurant.Application.Models`, `Restaurant.Application.Services` | Сценарии использования, DTO и маппинг доменных сущностей в модели |
| Infrastructure | `Restaurant.Infrastructure.EntityFramework` | EF Core, конфигурации, миграции и реализации репозиториев |
| Presentation | `Presentation/Restaurant.WebHost` | ASP.NET Core Web API, Swagger, контроллеры, DI и seed |

Application-слой не зависит от EF Core и Infrastructure: он работает через интерфейсы репозиториев и доменные сервисы. Маппинг сущностей в модели выполняется через AutoMapper (`ApplicationProfile`).

### Application-сервисы

| Сервис | Сценарии |
|---|---|
| `ClientApplicationService` | создание, получение, поиск по телефону, изменение и удаление клиента |
| `TableApplicationService` | получение столиков и подбор доступных столиков на интервал с учётом мест и занятости |
| `ReservationApplicationService` | создание, отмена, перенос брони и автоматическое аннулирование неявок через 15 минут |

### Presentation

- `ClientsController` — CRUD клиентов и поиск по телефону.
- `TablesController` — список столиков и свободные столики на интервал.
- `ReservationsController` — создание, отмена, перенос и запуск проверки неявок.
- Swagger UI: `http://localhost:5080/swagger`.
- При старте применяется миграция и добавляются тестовые клиенты и столики.
- `NoShowBackgroundService` раз в минуту аннулирует брони, по которым клиент не пришёл.

---

## Запуск

1. Создать базу данных PostgreSQL:

```sql
CREATE DATABASE restaurant_booking;
```

2. Проверить строку подключения в `Presentation/Restaurant.WebHost/appsettings.json`.
3. Назначить `Presentation/Restaurant.WebHost` запускаемым проектом.
4. Запустить профиль `http`:

```bash
dotnet run --project Presentation/Restaurant.WebHost
```

5. Открыть Swagger: `http://localhost:5080/swagger`.

---

## Тесты

Тесты написаны на **xUnit**. В Application-тестах репозитории замоканы через **Moq** — это unit-тесты бизнес-логики, EF-репозитории в тестах не поднимаются.

```bash
dotnet test Restaurant.Tests/Restaurant.Tests.csproj
```

Покрытие собирается так:

```bash
dotnet test Restaurant.Tests/Restaurant.Tests.csproj \
  --collect:"XPlat Code Coverage" \
  --settings Restaurant.Tests/coverlet.runsettings
```

Текущий результат: **24 теста**, покрытие **86.1%** по строкам, **83.7%** по методам и **72.8%** по ветвям. Покрытие считается по Domain, ValueObjects и Application; Infrastructure в него не входит.

---

## Технологии

- .NET 10
- Entity Framework Core 9
- PostgreSQL
- ASP.NET Core Web API
- Swagger (Swashbuckle)
- AutoMapper
- FluentValidation
- xUnit + Moq
- Clean Architecture (Domain, ValueObjects, Domain.Services, Repositories.Abstractions, Infrastructure.EntityFramework, Application, Presentation)
