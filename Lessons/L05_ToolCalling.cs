using System.ComponentModel;
using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 5 — Tool (function) calling
///
/// Concepts:
///   • LLMs can't check the time, read a database or do exact math. Tools fix that.
///   • You describe C# methods to the model; the model DECIDES when to call them and with what args.
///   • UseFunctionInvocation() runs the loop for you:
///       model asks for tool → .NET runs your method → result goes back → model answers.
///   • The [Description] attributes ARE the prompt for the tool. Write them carefully.
/// </summary>
public static class L05_ToolCalling
{
    public static async Task RunAsync(AiServices ai)
    {
        // Wrap the raw client with middleware that automatically executes tool calls.
        IChatClient client = new ChatClientBuilder(ai.Chat)
            .UseFunctionInvocation()
            .Build();

        var options = new ChatOptions
        {
            Tools =
            [
                AIFunctionFactory.Create(GetCurrentTime, "get_current_time"),
                AIFunctionFactory.Create(GetWeather, "get_weather"),
                AIFunctionFactory.Create(Multiply, "multiply"),
            ],
        };

        string question = Ui.Ask("Question",
            "What time is it in Asia/Dubai, what's the weather in Dubai, and what is 48213 * 9187?");

        Ui.Step("Model is thinking (watch for tool calls)...");
        var response = await client.GetResponseAsync(question, options);

        Ui.Step("Final answer");
        Ui.Ai(response.Text);

        Ui.Step("Behind the scenes — every message in the exchange");
        foreach (var message in response.Messages)
            foreach (var content in message.Contents)
            {
                switch (content)
                {
                    case FunctionCallContent call:
                        string args = call.Arguments is null
                            ? ""
                            : string.Join(", ", call.Arguments.Select(a => $"{a.Key}={a.Value}"));
                        Ui.Dim($"[{message.Role}] wants to call {call.Name}({args})");
                        break;
                    case FunctionResultContent result:
                        Ui.Dim($"[{message.Role}] tool returned: {result.Result}");
                        break;
                }
            }

        Ui.Dim("\nTry: add a tool `convert_currency(amount, from, to)` and ask 'How much is 100 USD in AED?'.");
    }

    // ---------- Tools: plain C# methods ----------

    [Description("Gets the current local date and time for an IANA time zone, e.g. 'Europe/London'.")]
    private static string GetCurrentTime([Description("IANA time zone id")] string timeZone)
    {
        Ui.Dim($"   ⚙ tool executed: get_current_time({timeZone})");
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz).ToString("yyyy-MM-dd HH:mm");
        }
        catch (TimeZoneNotFoundException)
        {
            return $"Unknown time zone '{timeZone}'.";
        }
    }

    [Description("Gets the current weather for a city.")]
    private static string GetWeather([Description("City name")] string city)
    {
        Ui.Dim($"   ⚙ tool executed: get_weather({city})");
        // Fake data — in real life you'd call a weather API here.
        int temp = Math.Abs(city.GetHashCode() % 20) + 15;
        return $"{city}: {temp}°C, sunny, light breeze";
    }

    [Description("Multiplies two integers exactly. Use this for any multiplication.")]
    private static long Multiply(long a, long b)
    {
        Ui.Dim($"   ⚙ tool executed: multiply({a}, {b})");
        return a * b;
    }
}
