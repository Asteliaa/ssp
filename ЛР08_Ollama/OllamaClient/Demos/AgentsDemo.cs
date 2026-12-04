using OllamaClient;
using OllamaClient.Agents;

static class AgentsDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         Ollama Intelligent Agent Demo                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        try
        {
            // Initialize the client
            var client = new OllamaApiClient();

            // Check if Ollama is running and get available models
            Console.WriteLine("🔍 Checking for available models...");
            var models = await client.ListModelsAsync();

            if (models.Count == 0)
            {
                Console.WriteLine("❌ No models found. Please install a model first.");
                Console.WriteLine("   Run: ollama pull llama2");
                Console.WriteLine("   Or:  ollama pull mistral");
                Console.WriteLine("   Or:  ollama pull codellama");
                return;
            }

            Console.WriteLine($"✅ Found {models.Count} model(s): {string.Join(", ", models)}");
            Console.WriteLine();

            // Select a model (prefer code-specific models if available)
            var model = models.FirstOrDefault(m => m.Contains("code") || m.Contains("codellama"))
            ?? models.First();
            Console.WriteLine($"📦 Using model: {model}");
            Console.WriteLine();

            // ====== DEMO 1: Code Assistant Agent ======
            Console.WriteLine("════════════════════════════════════════════════════════");
            Console.WriteLine("📝 DEMO 1: Code Assistant Agent");
            Console.WriteLine("════════════════════════════════════════════════════════");
            Console.WriteLine();

            var codeAssistantConfig = new AgentConfig
            {
                Model = model,
                SystemPrompt = "You are an expert programming assistant. Provide clear, " +
                "well-explained code examples with comments. Follow best " +
                "practices and explain your reasoning."
            };

            var codeAssistant = new CodeAssistantAgent(client, codeAssistantConfig, "C#");

            // Test queries for Code Assistant
            var queries = new[]
            {
                "Write a C# method to calculate the Fibonacci sequence using recursion",
                "How do I read a CSV file in C# using LINQ?",
                "Create a simple REST API endpoint in ASP.NET Core that returns a list of users"
            };

            foreach (var query in queries)
            {
                Console.WriteLine($"👤 User: {query}");
                Console.WriteLine();
                Console.WriteLine("🤖 Assistant: ");
                Console.WriteLine();

                var response = await codeAssistant.ProcessAsync(query);
                Console.WriteLine(response);
                Console.WriteLine();
                Console.WriteLine(new string('─', 80));
                Console.WriteLine();
            }

            // ====== DEMO 2: Code Review Agent ======
            Console.WriteLine("════════════════════════════════════════════════════════");
            Console.WriteLine("🔍 DEMO 2: Code Review Agent");
            Console.WriteLine("════════════════════════════════════════════════════════");
            Console.WriteLine();

            var codeReviewConfig = new AgentConfig
            {
                Model = model,
                SystemPrompt = "You are a senior software engineer specializing in code " +
                "reviews. Be thorough, constructive, and provide actionable " +
                "feedback."
            };

            var codeReviewer = new CodeReviewAgent(client, codeReviewConfig);

            // Sample code to review
            var codeToReview = @"
public class Calculator
{
    public int Add(string numbers)
    {
        if (string.IsNullOrEmpty(numbers))
            return 0;
        
        var parts = numbers.Split(',');
        var sum = 0;
        for (int i = 0; i < parts.Length; i++)
        {
            sum += int.Parse(parts[i]);
        }
        return sum;
    }

    public int Divide(int a, int b)
    {
        return a / b;
    }

    public List<int> GetPrimes(int limit)
    {
        var primes = new List<int>();
        for (int i = 2; i <= limit; i++)
        {
            var isPrime = true;
            for (int j = 2; j < i; j++)
            {
                if (i % j == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
                primes.Add(i);
        }
        return primes;
    }
}";

        Console.WriteLine("📄 Code to Review:");
        Console.WriteLine("```csharp");
        Console.WriteLine(codeToReview);
        Console.WriteLine("```");
        Console.WriteLine();
        Console.WriteLine("🔎 Review Results:");
        Console.WriteLine();

        var reviewResult = await codeReviewer.ProcessAsync(codeToReview);
        Console.WriteLine(reviewResult);
        Console.WriteLine();

        // ====== DEMO 3: Interactive Session ======
        Console.WriteLine("════════════════════════════════════════════════════════");
        Console.WriteLine("💬 DEMO 3: Interactive Session");
        Console.WriteLine("════════════════════════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("Type 'exit' to quit the interactive session.");
        Console.WriteLine();

        var interactiveAssistant = new CodeAssistantAgent(client, codeAssistantConfig);

        while (true)
        {
            Console.Write("👤 You: ");
            var userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput) || userInput.ToLower() == "exit")
            {
                Console.WriteLine("👋 Goodbye!");
                break;
            }

            Console.WriteLine();
            Console.WriteLine("🤖 Assistant: ");
            Console.WriteLine();

            var response = await interactiveAssistant.ProcessAsync(userInput);
            Console.WriteLine(response);
            Console.WriteLine();
            Console.WriteLine(new string('─', 80));
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Demo Completed Successfully!               ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
    }
    catch (HttpRequestException ex) when (ex.Message.Contains("Connection refused"))
    {
        Console.WriteLine();
        Console.WriteLine("❌ ERROR: Cannot connect to Ollama server.");
        Console.WriteLine();
        Console.WriteLine("Please make sure Ollama is running:");
        Console.WriteLine("  • Windows: Run 'ollama serve' in Command Prompt");
        Console.WriteLine("  • macOS/Linux: Run 'ollama serve' in Terminal");
        Console.WriteLine("  • Or download from: https://ollama.ai/download");
        Console.WriteLine();
        Console.WriteLine("Once Ollama is running, install a model:");
        Console.WriteLine("  • ollama pull llama2");
        Console.WriteLine("  • ollama pull mistral");
        Console.WriteLine("  • ollama pull codellama");
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"❌ ERROR: {ex.Message}");
        Console.WriteLine();
        Console.WriteLine($"Details: {ex}");
    }
    finally
    {
        Console.WriteLine();
    }
    }
}
