# GitHub Project: задачи для Coursework_Restaurant

## Как создать доску

1. Открыть репозиторий `Coursework_Restaurant` на GitHub.
2. Вкладка **Projects** → **New project**.
3. Выбрать шаблон **Board**.
4. Название: `Coursework_Restaurant`.
5. Оставить колонки **Todo**, **In Progress**, **Done**.
6. Создавать Issues и перетаскивать их по колонкам.

Для каждой задачи ниже:
- **Issues** → **New issue**;
- скопировать название и описание;
- создать Issue;
- справа выбрать **Projects** → `Coursework_Restaurant`;
- выставить статус: `Done`, `In Progress` или `Todo`;
- выполненные задачи можно закрыть.

---

## Done

### 1. Domain Layer
**Описание:** сущности `Client`, `Table`, `Reservation`, value objects `PersonName`, `Phone`, доменные исключения, `ReservationService`, интерфейсы репозиториев, ER- и Use Case-диаграммы.

### 2. Infrastructure Layer
**Описание:** `ApplicationDbContext`, EF-конфигурации, миграция `InitialMigration`, реализации репозиториев `EFRepository`, `ClientRepository`, `TableRepository`, `ReservationRepository`.

### 3. Application Layer
**Описание:** `Application.Models`, `Application.Services`, AutoMapper-профиль, сценарии клиентов, столиков и броней.

### 4. Тесты
**Описание:** xUnit + Moq, 24 теста для домена и Application-слоя, покрытие бизнес-логики.

---

## In Progress

### 5. Presentation: создать WebHost и Program
**Описание:** проект `Presentation/Restaurant.WebHost`, `Program.cs`, подключение контроллеров, запуск приложения.

### 6. Presentation: подключить Swagger
**Описание:** `AddEndpointsApiExplorer`, `AddSwaggerGen`, `UseSwagger`, `UseSwaggerUI`. Swagger UI должен открываться на `/swagger`.

### 7. Presentation: DI для DbContext и репозиториев
**Описание:** регистрация `ApplicationDbContext`, `IClientRepository`, `ITableRepository`, `IReservationRepository`, Application-сервисов и AutoMapper.

### 8. Presentation: контроллер клиентов
**Описание:** `GET /api/v1/clients`, `GET /api/v1/clients/{id}`, `GET /api/v1/clients/by-phone/{phone}`, `POST /api/v1/clients`, `PUT /api/v1/clients/{id}`, `DELETE /api/v1/clients/{id}`.

### 9. Presentation: контроллер столиков
**Описание:** `GET /api/v1/tables`, `GET /api/v1/tables/{id}`, `GET /api/v1/tables/available?startTime=&endTime=&guestsCount=`.

### 10. Presentation: контроллер броней
**Описание:** `GET /api/v1/reservations/{id}`, `GET /api/v1/reservations?clientId=`, `POST /api/v1/reservations`, `POST /api/v1/reservations/{id}/cancel`, `POST /api/v1/reservations/{id}/transfer`.

### 11. Presentation: обработка ошибок
**Описание:** middleware/`IExceptionHandler`, который переводит доменные исключения в HTTP-коды `400`, `404`, `409`.

### 12. Presentation: валидация запросов
**Описание:** FluentValidation для Request-моделей: обязательные поля, будущее время, конец позже начала, количество гостей больше нуля.

### 13. Presentation: seed и миграции
**Описание:** применение миграции при запуске и начальные данные: 2–3 столика с окнами бронирования и 2 клиента.

### 14. Presentation: README и .http
**Описание:** инструкция запуска, PostgreSQL, Swagger, описание эндпоинтов и `.http`-файл со сценарием проверки.

---

## Todo

### 15. Финальная проверка Swagger
**Описание:** запустить приложение, открыть `/swagger`, проверить все эндпоинты через `Try it out`, исправить ошибки.

### 16. Подготовить PR и защиту
**Описание:** оформить Pull Request `PresentationLayer → main`, проверить README и сценарий демонстрации.
