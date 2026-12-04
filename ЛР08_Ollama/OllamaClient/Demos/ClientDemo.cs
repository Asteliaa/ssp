using OllamaClient;
using OllamaClient.Agents;

static class ClientDemo
{
    public static async Task RunAsync()
    {
        try
        {
            Console.WriteLine("Ollama API Client Demo");
            Console.WriteLine("======================");
            Console.WriteLine();

            var client = new OllamaApiClient();

            // Test 1: List available models
            Console.WriteLine("Fetching list of available models...");
            var models = await client.ListModelsAsync();

            if (models.Count == 0)
            {
                Console.WriteLine("No models found. Please install a model first (e.g., 'ollama pull llama2')");
                return;
            }

            Console.WriteLine($"Found {models.Count} model(s):");
            foreach (var model in models)
            {
                Console.WriteLine($"  - {model}");
            }
            Console.WriteLine();

            // Test 2: Generate a response using the first model
            var selectedModel = models.FirstOrDefault(m => m.StartsWith("llama3.2")) ?? models.First();
            Console.WriteLine($"Generating response using model: {selectedModel}");
            Console.WriteLine("Prompt: Explain what is a neural network in one sentence");
            Console.WriteLine();

            // Non-streaming example
            Console.WriteLine("--- Non-streaming response ---");
            var response = await client.GenerateAsync(
            selectedModel,
            "Explain what is a neural network in one sentence"
            );
            Console.WriteLine(response);
            Console.WriteLine();

            // Streaming example
            Console.WriteLine("--- Streaming response ---");
            Console.WriteLine("Prompt: Write a haiku about programming");
            Console.WriteLine();

            await foreach (var chunk in client.GenerateStreamAsync(
            selectedModel,
            "Write a haiku about programming",
            cancellationToken: CancellationToken.None))
            {
                Console.Write(chunk);
            }
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Demo completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Details: {ex}");

            if (ex.Message.Contains("Connection refused") || ex.Message.Contains("No connection"))
            {
                Console.WriteLine();
                Console.WriteLine("Make sure Ollama is running:");
                Console.WriteLine("  - Windows: Run 'ollama serve' in Command Prompt");
                Console.WriteLine("  - Linux/macOS: Run 'ollama serve' in Terminal");
                Console.WriteLine("  - Or download from: https://ollama.ai/download");
            }
        }
        finally
        {
            Console.WriteLine();
        }
    }
}
