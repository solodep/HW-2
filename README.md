
## 1) Быстрый старт

### Через Visual Studio
1. Откройте **`FinanceSolution.sln`**.
2. Поставьте **`Finance.Cli`** стартовым проектом (*Set as Startup Project*).
3. **Ctrl+F5** — при первом запуске автоматически создаются демоданные (2 счёта, 2 категории, 2 операции).

### Через .NET CLI
```bash
dotnet build ./src/Finance.Cli/Finance.Cli.csproj -c Release
dotnet run --project ./src/Finance.Cli/Finance.Cli.csproj
```

### Self-contained .exe (Windows x64)
```bash
dotnet publish ./src/Finance.Cli/Finance.Cli.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```
EXE будет в `src/Finance.Cli/bin/Release/net8.0/win-x64/publish/`.

---

## 2) Архитектура решения

```
FinanceSolution.sln
└─ src/
   ├─ Finance.Domain/           # Домен: сущности, фабрика, сервис баланса, интерфейсы репозиториев
   ├─ Finance.Application/      # Прикладной слой: фасад, команды, аналитика (визиторы), интерфейс сериализации
   ├─ Finance.Infrastructure/   # Реализации: InMemory БД, прокси‑кэш, сериализаторы CSV/JSON/YAML, DI
   └─ Finance.Cli/              # Консольный UI (только ввод/вывод), Program.cs со строгим меню
```

**Domain**: `BankAccount`, `Category` (Income/Expense), `Operation` (Income/Expense);
`DomainFactory` (валидация при создании), `BalanceService` (пересчёт), интерфейсы репозиториев.

**Application**: `FinanceFacade` (единая точка входа для UI); команды:
`CreateAccountCommand`, `CreateCategoryCommand`, `AddOperationCommand`; декоратор метрик
`CommandMetricsDecorator`; аналитика: `IncomeExpenseVisitor`, `CategorySumVisitor`;
интерфейс `IFileSerializer` и сервис `AnalyticsService`.

**Infrastructure**: `InMemoryDatabase` (репозитории + UoW), `Cached*RepositoryProxy` (прокси‑кэш),
сериализаторы: `JsonSerializerImpl`, `YamlSerializerImpl`, `CsvSerializerImpl` (шаблонный метод),
DI‑расширение `ServiceCollectionExtensions.AddFinance(...)` — связывает всё через интерфейсы.

**Cli**: минимальный UI, только взаимодействие с пользователем; бизнес‑логики нет.

---

## 3) Реализованные требования

- CRUD‑сценарии: создание счёта, создание категории, добавление операции.
- Пересчёт баланса по операциям (`BalanceService`).
- Импорт/экспорт: **CSV**, **JSON**, **YAML**.
- Аналитика: доходы vs расходы за период; группировка по категориям.
- Фасады/команды/декораторы/прокси/шаблонный метод/визиторы/фабрика (см. ниже).

---

## 4) Паттерны GoF и где искать

- **Facade** — `Finance.Application/Facade/FinanceFacade.cs`
- **Command** — `Finance.Application/Commands/*`
- **Decorator** — `Finance.Application/Commands/Decorators/CommandMetricsDecorator.cs`
- **Template Method** — `Finance.Infrastructure/Files/Serialization/BaseSerializer.cs` + `Csv/Json/YamlSerializerImpl`
- **Proxy** — `Finance.Infrastructure/Persistence/Proxies/*`
- **Visitor** — `Finance.Application/Analytics/*`
- **Factory** — `Finance.Domain/Factories/DomainFactory.cs`

---

## 5) SOLID и GRASP (коротко)

- **SRP** — сущности отвечают за состояние, импорт/экспорт/DI вынесены в инфраструктуру.
- **OCP** — новый формат файла = новый сериализатор без правок клиентского кода.
- **ISP** — узкие `I...Repository` без «толстых» интерфейсов.
- **DIP** — зависимости на абстракции (`IFileSerializer`, `I...Repository`), внедрение через DI.
- **GRASP**: Controller (Facade), Low Coupling / High Cohesion, Pure Fabrication в инфраструктуре.

---

## 6) Форматы данных

**CSV** (разделитель `;`, дата — ISO 8601):

- `accounts.csv`
  ```
  id;name;balance
  <Guid>;<string>;<decimal>
  ```

- `categories.csv`
  ```
  id;type;name
  <Guid>;(Income|Expense);<string>
  ```

- `operations.csv`
  ```
  id;type;accountId;categoryId;amount;date;description
  <Guid>;(Income|Expense);<Guid>;<Guid или пусто>;<decimal>;<ISO8601>;<string>
  ```

**JSON** — файл `data.json`. **YAML** — файл `data.yaml`. Оба используют структуру:
```json
{
  "accounts": [ { "id": "…", "name": "Основной", "balance": 0.0 } ],
  "categories": [ { "id": "…", "type": "Income", "name": "Зарплата" } ],
  "operations": [ { "id": "…", "type": "Income", "bankAccountId": "…", "categoryId": "…", "amount": 5000.0, "date": "2025-10-19T12:30:00Z", "description": "Октябрь" } ]
}
```

В папке **`samples`** лежат готовые примеры **CSV/JSON/YAML** — можно сразу проверить импорт.

---

## 7) Сценарии использования (меню)

1. **Создать счёт** → имя + начальный баланс → возвращается Guid.
2. **Создать категорию** → Income/Expense + название → Guid.
3. **Добавить операцию** → выбрать счёт/категорию/сумму/дату/описание.
4. **Показать срез** → вывод всех счетов/категорий/операций.
5. **Пересчитать баланс** → привести баланс счёта к сумме операций.
6. **Импорт/экспорт** → указать папку (`.` или `samples`) и формат (`csv|json|yaml`).
7. **Аналитика** → доходы/расходы за период или группировка по категориям.
