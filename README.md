# Учёт финансов — Домашняя работа №2 (Паттерны проектирования)

Консольное приложение для учёта личных финансов: счета, категории, операции, аналитика, импорт/экспорт и сохранение состояния между запусками.

## Возможности
- Создание счетов, категорий и операций (доход/расход).  
- Аналитика:
  - нетто (доходы − расходы) за период,
  - агрегирование по категориям.
- Импорт из **JSON/CSV**, экспорт в **JSON/CSV**.
- Пересчёт баланса счёта при рассинхронизации.
- Замер времени выполнения пользовательских сценариев (Команда + Декоратор).
- Автозагрузка состояния при старте и автосохранение при выходе (без БД).
- DI-контейнер (Microsoft.Extensions.DependencyInjection).

Структура проекта
DZ2/
  Domain/
    BankAccount.cs
    Category.cs
    Operation.cs
  Services/
    DomainFactory.cs
    CommandInvoker.cs
    TimingCommandDecorator.cs
    AnalyticsService.cs
    BalanceRecalculator.cs
  Commands/
    ICommand.cs
    CommandBase.cs
    AddOperationCommand.cs
  Facades/
    FinanceFacade.cs
  Infrastructure/
    Import/
      ImportTemplate.cs
      JsonImporter.cs
      CsvImporter.cs
    Export/
      IExportVisitor.cs
      JsonExportVisitor.cs
      CsvExportVisitor.cs
      DataSnapshot.cs
    Repositories/
      Contracts.cs
      InMemoryStore.cs
      CachingProxy.cs
  Program.cs
  README.md

  Как пользоваться (консольное меню)

При запуске:

Загружается state.json (если есть).

При наличии — импортируется import.json и/или import.csv.

Если данных нет — создаются демо-сущности.

Отображается меню:

1 — добавить доход

2 — добавить расход

3 — показать счета и операции

4 — сохранить состояние сейчас

5 — пересчитать балансы

6 — экспорт JSON/CSV

Форматы импорт/экспорт
JSON (import.json / state.json / export.json)
{
  "accounts": [{ "name": "Карта", "balance": 3000 }],
  "categories": [
    { "type": "Income", "name": "Зарплата" },
    { "type": "Expense", "name": "Еда" }
  ],
  "operations": [
    { "type": "Income", "account": "Карта", "category": "Зарплата", "amount": 5000, "description": "Премия", "date": "2025-11-08" },
    { "type": "Expense", "account": "Карта", "category": "Еда", "amount": 750, "description": "Обед", "date": "2025-11-08" }
  ]
}

CSV (import.csv / export.csv.txt)

Разделитель ;, первая строка — шапка:

type;account;category;amount;description;date
Income;Карта;Зарплата;2000;Бонус;2025-11-08
Expense;Карта;Еда;450;Ланч;2025-11-08

Архитектура и паттерны
Доменные сущности

BankAccount: Id, Name, Balance, InitialBalance.

Category: Id, Type (Income|Expense), Name.

| Паттерн             | Реализация                                                                | Зачем                                                                                  |
| ------------------- | ------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| **Factory**         | `DomainFactory`                                                           | Централизованное создание и валидация доменных объектов (без дублирования).            |
| **Facade**          | `FinanceFacade`                                                           | Единая точка работы с доменом: добавление счетов/категорий/операций, выдача коллекций. |
| **Command**         | `AddOperationCommand` (+ `CommandBase`)                                   | Сценарии как команды — удобно декорировать и исполнять.                                |
| **Decorator**       | `TimingCommandDecorator`                                                  | Измерение времени выполнения любой команды.                                            |
| **Template Method** | `ImportTemplate` + `JsonImporter`, `CsvImporter`                          | Общая логика загрузки, различается только парсинг формата.                             |
| **Visitor**         | `IExportVisitor`, `JsonExportVisitor`, `CsvExportVisitor`, `DataSnapshot` | Выгрузка данных в разные форматы без изменений домена.                                 |
| **Proxy**           | `CachingProxy` поверх `InMemoryStore`                                     | In-memory кэш + делегирование в базовое хранилище (имитация БД).                       |


SOLID / GRASP

SRP: каждый класс делает одно (фабрика — создание; фасад — сценарии; команда — действие; декоратор — метрика; и т.д.).

OCP: добавление новых форматов импорта/экспорта или новых команд — без правок существующего кода.

DIP: фасад зависит от интерфейсов репозиториев; внедрение через DI-контейнер.

LSP/ISP: интерфейсы репозиториев узкие; реализации взаимозаменяемы.

High Cohesion / Low Coupling: модули связаны интерфейсами; домен не «знает» про экспорт/импорт.

DI-контейнер

Microsoft.Extensions.DependencyInjection: регистрации AddSingleton для фабрики, фасада, сервисов и репозиториев.

Прокси CachingProxy оборачивает InMemoryStore.

