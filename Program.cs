using System;
using System.IO;
using System.Linq; // для Any(), FirstOrDefault(), Where(), ToList()
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using DZ2.Domain;
using DZ2.Services;
using DZ2.Facades;
using DZ2.Commands;
using DZ2.Infrastructure.Import;
using DZ2.Infrastructure.Export;
using DZ2.Infrastructure.Repositories;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// ---------------- DI-КОНТЕЙНЕР ----------------
var services = new ServiceCollection();

// Репозитории: базовое "хранилище"
services.AddSingleton<InMemoryStore>();

// Прокси-кэш поверх "хранилища"
services.AddSingleton<IBankAccountRepository>(sp =>
{
    var store = sp.GetRequiredService<InMemoryStore>();
    return new CachingProxy(store, store, store);
});
services.AddSingleton<ICategoryRepository>(sp =>
{
    var store = sp.GetRequiredService<InMemoryStore>();
    return new CachingProxy(store, store, store);
});
services.AddSingleton<IOperationRepository>(sp =>
{
    var store = sp.GetRequiredService<InMemoryStore>();
    return new CachingProxy(store, store, store);
});

// Доменные сервисы
services.AddSingleton<DomainFactory>();
services.AddSingleton<FinanceFacade>();
services.AddSingleton<CommandInvoker>();
services.AddSingleton<AnalyticsService>();
services.AddSingleton<BalanceRecalculator>();

// Сборка провайдера DI
var provider = services.BuildServiceProvider();

// -------------------------------------------------
var factory = provider.GetRequiredService<DomainFactory>();
var finance = provider.GetRequiredService<FinanceFacade>();
var invoker = provider.GetRequiredService<CommandInvoker>();
var analytics = provider.GetRequiredService<AnalyticsService>();
var recalculator = provider.GetRequiredService<BalanceRecalculator>();

// =================================================
// ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ: импорт/состояние/экспорт
// =================================================

void TryImport(FinanceFacade f, DomainFactory fact, string path)
{
    try
    {
        if (!File.Exists(path)) return;

        if (path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            var imp = new JsonImporter(f, fact);
            imp.Load(path);
            Console.WriteLine($"Импорт JSON выполнен: {path}");
        }
        else if (path.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
        {
            var imp = new CsvImporter(f, fact);
            imp.Load(path);
            Console.WriteLine($"Импорт CSV выполнен: {path}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Импорт] Ошибка для {path}: {ex.Message}");
    }
}

void LoadState(FinanceFacade f, DomainFactory fact, string path = "state.json")
{
    try
    {
        if (!File.Exists(path)) return;
        var imp = new JsonImporter(f, fact);
        imp.Load(path);
        Console.WriteLine($"[STATE] Загружено состояние: {path}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[STATE] Ошибка загрузки: {ex.Message}");
    }
}

void SaveState(FinanceFacade f, string path = "state.json")
{
    try
    {
        var snapshot = new DataSnapshot(f.GetAccounts(), f.GetCategories(), f.GetOperations());
        var visitor = new JsonExportVisitor();
        snapshot.Accept(visitor);
        File.WriteAllText(path, visitor.GetResult(), Encoding.UTF8);
        Console.WriteLine($"[STATE] Сохранено состояние: {path}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[STATE] Ошибка сохранения: {ex.Message}");
    }
}

void ExportAll(FinanceFacade f)
{
    var snapshot = new DataSnapshot(f.GetAccounts(), f.GetCategories(), f.GetOperations());

    var csvVisitor = new CsvExportVisitor();
    snapshot.Accept(csvVisitor);
    File.WriteAllText("export.csv.txt", csvVisitor.GetResult(), Encoding.UTF8);
    Console.WriteLine("Экспорт CSV -> export.csv.txt");

    var jsonVisitor = new JsonExportVisitor();
    snapshot.Accept(jsonVisitor);
    File.WriteAllText("export.json", jsonVisitor.GetResult(), Encoding.UTF8);
    Console.WriteLine("Экспорт JSON -> export.json");
}

// =================================================
// === АВТО-ЗАГРУЗКА / ИМПОРТ ПРИ СТАРТЕ
// =================================================

LoadState(finance, factory);               // сначала пробуем состояние
TryImport(finance, factory, "import.json"); // затем импорт, если файлы есть
TryImport(finance, factory, "import.csv");

// Если данных нет — создаём демо
if (!finance.GetAccounts().Any())
{
    var account = finance.AddAccount("Основной счет", 10000m);
    var salary = finance.AddCategory(CategoryType.Income, "Зарплата");
    var food = finance.AddCategory(CategoryType.Expense, "Кафе");

    invoker.Run(new AddOperationCommand(finance, account, salary, OperationType.Income, 50000, "Месячная зарплата"));
    invoker.Run(new AddOperationCommand(finance, account, food, OperationType.Expense, 1200, "Кофе и десерт"));
}

// =================================================
// === СТАРТОВЫЙ ВЫВОД И АНАЛИТИКА
// =================================================

Console.WriteLine("\n=== СЧЕТА ===");
foreach (var acc in finance.GetAccounts())
    Console.WriteLine(acc);

Console.WriteLine("\n=== ОПЕРАЦИИ ===");
foreach (var op in finance.GetOperations())
    Console.WriteLine($" - {op}");

var from = DateTime.Today.AddDays(-7);
var toInclusive = DateTime.Today.AddDays(1).AddTicks(-1);

var net = analytics.GetNetChange(from, toInclusive);
Console.WriteLine($"\nНетто за 7 дней: {net}₽");

var totalsByCat = analytics.GetTotalsByCategory(from, toInclusive);
Console.WriteLine("По категориям:");
foreach (var kv in totalsByCat)
{
    var cat = finance.FindCategoryById(kv.Key);
    var name = cat != null ? cat.Name : $"Категория #{kv.Key}";
    Console.WriteLine($" - {name}: {kv.Value}₽");
}

// Пересчёт балансов
foreach (var a in finance.GetAccounts())
{
    recalculator.Recalculate(a);
    Console.WriteLine($"После пересчёта: {a}");
}

// =================================================
// === ПРОСТОЕ КОНСОЛЬНОЕ МЕНЮ
// =================================================

string ReadNotEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
        Console.WriteLine("Поле не может быть пустым.");
    }
}

decimal ReadAmount(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (decimal.TryParse(s, out var val) && val > 0) return val;
        Console.WriteLine("Введите положительное число, например 1250.50");
    }
}

BankAccount EnsureMenuAccount()
{
    var first = finance.GetAccounts().FirstOrDefault();
    if (first != null) return first;

    var name = ReadNotEmpty("Название счёта: ");
    var start = ReadAmount("Стартовый баланс: ");
    return finance.AddAccount(name, start);
}

Category EnsureMenuCategory(OperationType type)
{
    var list = finance.GetCategories()
                      .Where(c => (type == OperationType.Income && c.Type == CategoryType.Income) ||
                                  (type == OperationType.Expense && c.Type == CategoryType.Expense))
                      .ToList();

    if (list.Count > 0)
    {
        Console.WriteLine("Доступные категории:");
        for (int i = 0; i < list.Count; i++)
            Console.WriteLine($"{i + 1}. {list[i].Name}");
        Console.Write("Выберите номер или 0 — создать новую: ");
        if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 1 && idx <= list.Count)
            return list[idx - 1];
    }

    var name = ReadNotEmpty("Название новой категории: ");
    var catTyp = (type == OperationType.Income) ? CategoryType.Income : CategoryType.Expense;
    return finance.AddCategory(catTyp, name);
}

while (true)
{
    Console.WriteLine("\n=== МЕНЮ ===");
    Console.WriteLine("1. Добавить доход");
    Console.WriteLine("2. Добавить расход");
    Console.WriteLine("3. Показать счёта и операции");
    Console.WriteLine("4. Сохранить состояние сейчас");
    Console.WriteLine("5. Пересчитать балансы");
    Console.WriteLine("6. Экспорт (JSON/CSV)");
    Console.WriteLine("0. Выход");
    Console.Write("Ваш выбор: ");
    var choice = Console.ReadLine();

    if (choice == "0") break;

    if (choice == "1" || choice == "2")
    {
        var type = (choice == "1") ? OperationType.Income : OperationType.Expense;
        var acc = EnsureMenuAccount();
        var cat = EnsureMenuCategory(type);
        var amount = ReadAmount("Сумма: ");
        Console.Write("Описание (опционально): ");
        var desc = Console.ReadLine();

        var cmd = new AddOperationCommand(finance, acc, cat, type, amount, desc);
        invoker.Run(cmd);
        Console.WriteLine("Операция добавлена.");
    }
    else if (choice == "3")
    {
        Console.WriteLine("\n=== СЧЕТА ===");
        foreach (var a in finance.GetAccounts())
            Console.WriteLine(a);

        Console.WriteLine("\n=== ОПЕРАЦИИ ===");
        foreach (var o in finance.GetOperations())
            Console.WriteLine($" - {o}");
    }
    else if (choice == "4")
    {
        SaveState(finance);
    }
    else if (choice == "5")
    {
        foreach (var a in finance.GetAccounts())
        {
            recalculator.Recalculate(a);
            Console.WriteLine($"После пересчёта: {a}");
        }
    }
    else if (choice == "6")
    {
        ExportAll(finance);
    }
}

// =================================================
// === ЗАВЕРШЕНИЕ (автосохранение)
// =================================================

SaveState(finance);
Console.WriteLine("\nРабота завершена. Нажмите Enter для выхода...");
Console.ReadLine();
