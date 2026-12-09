using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 2 — System prompts, temperature, streaming
///
/// Concepts:
///   • Messages have ROLES: System (rules/persona), User (input), Assistant (model output).
///   • Temperature controls randomness: 0 = deterministic-ish, 1+ = creative.
///   • Streaming prints tokens as they are generated → much better UX for long answers.
/// </summary>
public static class L02_StreamingAndRoles
{
    public static async Task RunAsync(AiServices ai)
    {
        string topic = Ui.Ask("Topic for a short story", "a robot learning to cook");

        foreach (float temperature in new[] { 0.0f, 1.2f })
        {
            Ui.Step($"Streaming with temperature = {temperature}");

            List<ChatMessage> messages =
            [
                new(ChatRole.System, "You are a children's author. Write exactly 3 sentences. No title."),
                new(ChatRole.User, $"Write a story about {topic}."),
            ];

            var options = new ChatOptions { Temperature = temperature, MaxOutputTokens = 200 };

            // GetStreamingResponseAsync yields small "updates" (a few tokens each) as they arrive.
            await foreach (ChatResponseUpdate update in ai.Chat.GetStreamingResponseAsync(messages, options))
            {
                Ui.AiInline(update.Text);
            }
            Console.WriteLine();
        }

        Ui.Dim("\nTry: change the System message to 'You are a pirate' and run again.");
        Ui.Dim("Rule of thumb: temperature 0 for extraction/classification, 0.7–1.0 for creative writing.");
    }
}
