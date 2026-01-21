# SchoolSystem API

ASP.NET Core Web API для управления учениками и классами в школе.

## 🏗️ Архитектура проекта

Проект построен по принципам **чистой архитектуры**:

- **SchoolSystem.Domain** - бизнес-сущности (Student, Class)
- **SchoolSystem.Application** - DTO, сервисы, бизнес-логика
- **SchoolSystem.Infrastructure** - работа с БД (Entity Framework)
- **SchoolSystem.API** - контроллеры, точка входа

## 🚀 Быстрый старт

### 1. Запуск базы данных
```bash
docker-compose up -d
```
### 2. Запуск приложения
Откройте проект в Rider/Visual Studio

Выберите `SchoolSystem.API` как `Startup Project`

Нажмите `Run (F5)`
### 3. Откройте Swagger
Перейдите по адресу: [http://localhost:5174/swagger](http://localhost:5174/swagger)
## 📚 API Endpoints

### Ученики (Students)
| Метод | Endpoint | Описание |
|-------|----------|----------|
| GET | `/api/Students` | Получить всех учеников |
| GET | `/api/Students/{id}` | Получить ученика по ID |
| POST | `/api/Students` | Создать нового ученика |
| PUT | `/api/Students/{id}` | Обновить ученика |
| DELETE | `/api/Students/{id}` | Удалить ученика |

### Классы (Classes)
| Метод | Endpoint | Описание |
|-------|----------|----------|
| GET | `/api/Classes` | Получить все классы |
| GET | `/api/Classes/{id}` | Получить класс по ID |
| POST | `/api/Classes` | Создать новый класс |
| PUT | `/api/Classes/{id}` | Обновить класс |
| DELETE | `/api/Classes/{id}` | Удалить класс |

## 📝 Примеры запросов

### Создание класса
```json
POST /api/Classes
{
  "name": "10-A",
  "year": 10
}

POST /api/Students
{
  "firstName": "Иван",
  "lastName": "Петров",
  "dateOfBirth": "2007-05-15T00:00:00Z",
  "classId": 1
}
```
## 🛠️ Технологии
- **.NET 9** - платформа разработки
- **Entity Framework Core** - ORM для работы с БД
- **PostgreSQL** - база данных
- **Docker** - контейнеризация БД
- **Swagger** - документация API
- **Clean Architecture** - чистая архитектура

## 📁 Структура проекта
SchoolSystem/

├── SchoolSystem.API/ # Контроллеры, Program.cs

├── SchoolSystem.Application/ # DTO, сервисы, исключения

├── SchoolSystem.Domain/ # Сущности (Student, Class)

├── SchoolSystem.Infrastructure/ # DbContext, конфигурация БД

├── docker-compose.yml # Конфигурация PostgreSQL

├── README.md # Эта документация

└── SchoolSystem.sln # Файл решения

## 🔧 Особенности реализации
- Валидация DTO с кастомными атрибутами
- Глобальная обработка ошибок через Middleware
- Каскадное удаление классов с учениками
- Автоматическое создание БД при запуске
- Включение связанных данных (ученики в классах)

## 📄 Лицензия
MIT