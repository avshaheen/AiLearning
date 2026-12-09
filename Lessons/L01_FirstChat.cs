using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 1 — Your first LLM call
///
/// Concepts:
///   • An LLM is a function: text in -> text out.
///   • IChatClient is the .NET abstraction over any chat model.
///   • Every call costs "tokens" (≈ ¾ of a word). Tokens = money + latency.
/// </summary>
public static class L01_FirstChat
{
    public static async Task RunAsync(AiServices ai)
    {
        string question = Ui.Ask("Ask the model anything", "Explain what a large language model is in 2 sentences.");

        Ui.Step("Calling the model...");
        var started = DateTime.UtcNow;

        ChatResponse response = await ai.Chat.GetResponseAsync(question);

        Ui.Ai(response.Text);

        Ui.Step("What came back (besides text)");
        Ui.Info($"Latency     : {(DateTime.UtcNow - started).TotalMilliseconds:N0} ms");
        Ui.Info($"Model       : {response.ModelId}");
        Ui.Info($"Finish      : {response.FinishReason}");
        if (response.Usage is { } usage)
            Ui.Info($"Tokens      : {usage.InputTokenCount} in + {usage.OutputTokenCount} out = {usage.TotalTokenCount}");

        Ui.Dim("\nTry: ask the same question twice. Do you get identical answers? (Lesson 2 explains why not.)");
    }
}
