using OllamaClient.Models;

namespace OllamaClient.Agents;

// Агент из простого примера методички (переведен на общий базовый класс Agent)
public class FactorialAgent : Agent
{
    public FactorialAgent(OllamaApiClient client, string model)
        : base(client, new AgentConfig
        {
            Model = model,
            SystemPrompt = "You are a math assistant specialized in calculating factorials."
        }) { }

    public override async Task<string> ProcessAsync(string input)
    {
        var prompt = $"""
        Calculate the factorial of {input}.
        Show the step-by-step calculation and the final result.
        If the number is large, explain the result in scientific notation.
        """;

        return await _client.GenerateAsync(_config.Model, prompt, _config.SystemPrompt);
    }
}
