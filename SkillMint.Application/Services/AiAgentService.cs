
using Microsoft.SemanticKernel;
using System.Text.Json;

namespace SkillMint.Application.Services;

public class AiAgentService
{
    private readonly Kernel _kernel;

    public AiAgentService(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> GenerateBusinessAsync(string skill)
    {
        var prompt = $@"
Return ONLY valid JSON in this format:

{{
  ""services"": [""string""],
  ""pricing"": {{
     ""basic"": number,
     ""standard"": number,
     ""premium"": number
  }},
  ""incomeEstimate"": {{
     ""monthly_min"": number,
     ""monthly_max"": number
  }},
  ""marketScore"": number
}}

Skill: {skill}
";

        var result = await _kernel.InvokePromptAsync(prompt);

        return result.ToString();
    }
}
