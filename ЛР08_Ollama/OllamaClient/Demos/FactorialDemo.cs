using OllamaClient;
using OllamaClient.Agents;

static class FactorialDemo
{
    public static async Task RunAsync()
    {
        try
        {
            var client = new OllamaApiClient();
            var models = await client.ListModelsAsync();

            if (!models.Any())
            {
                Console.WriteLine("❌ No models found. Install: ollama pull llama2");
                return;
            }

            var model = models.FirstOrDefault(m => m.StartsWith("llama3.2")) ?? models.First();
            Console.WriteLine($"📦 Using model: {model}\n");
            Console.WriteLine("🔢 Factorial Calculator");
            Console.WriteLine("======================\n");

            var factorialAgent = new FactorialAgent(client, model);

            Console.Write("Enter a number to calculate factorial: ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int n) || n < 0)
            {
                Console.WriteLine("❌ Please enter a valid positive integer.");
                return;
            }

            Console.WriteLine($"\n🧮 Calculating {n}! ...\n");
            Console.WriteLine("🤖 Result:\n");

            var result = await factorialAgent.ProcessAsync(n.ToString());
            Console.WriteLine(result);
            Console.WriteLine("\n✅ Done!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            Console.WriteLine("\nMake sure Ollama is running: ollama serve");
        }
    }
}
