using System.Text;
using OllamaClient;

class Program
{
    // Один пункт меню: номер задания из методички
    record Item(string Key, string Title, Func<Task> Run);

    static readonly Item[] Items =
    {
        new("1", "Задание 1. Ollama и модели", ShowModelsAsync),
        new("2.1", "Задание 2. Клиент REST API - малый пример (факториал)", FactorialDemo.RunAsync),
        new("2.2", "Задание 2. Клиент REST API - все методы клиента", ClientDemo.RunAsync),
        new("3", "Задание 3. Системные промпты (пример A)", TasksDemo.TaskAAsync),
        new("4", "Задание 4. Потоковая генерация (пример C)", TasksDemo.TaskCAsync),
        new("5.1", "Задание 5. Агент с контекстом (пример B)", TasksDemo.TaskBAsync),
        new("5.2", "Задание 5. Агенты: помощник, ревьюер и диалог (долго)", AgentsDemo.RunAsync),
        new("6", "Задание 6. Конвейер агентов (пример D, опциональное)", TasksDemo.TaskDAsync)
    };

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("========== ЛР8: клиент локальной LLM Ollama ==========");
            foreach (var i in Items)
                Console.WriteLine($"  {i.Key,-4} {i.Title}");
            Console.WriteLine("  0    Выход");
            Console.Write("Введи номер и нажми Enter: ");

            var choice = Console.ReadLine()?.Trim().Replace(',', '.');
            if (choice == null || choice == "0") break;

            var item = Items.FirstOrDefault(i => i.Key == choice);
            if (item == null)
            {
                Console.WriteLine("Нет такого пункта");
                continue;
            }

            await RunItemAsync(item);

            Console.WriteLine();
            Console.Write("--- Конец. Enter - вернуться в меню ---");
            Console.ReadLine();
        }
    }

    static async Task RunItemAsync(Item item)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {item.Title} ===");
        Console.WriteLine();

        try
        {
            await item.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.WriteLine("Проверь, что Ollama запущена (localhost:11434)");
        }
    }

    static async Task ShowModelsAsync()
    {
        var models = await new OllamaApiClient().ListModelsAsync();
        Console.WriteLine("Установленные модели:");
        foreach (var model in models)
            Console.WriteLine($"  - {model}");

        Console.WriteLine();
        foreach (var need in new[] { "codellama:7b", "deepseek-coder:6.7b" })
            Console.WriteLine($"{need}: {(models.Contains(need) ? "установлена" : "НЕ найдена, нужно: ollama pull " + need)}");
    }
}
