using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 3 — Prompt engineering: templates & few-shot examples
///
/// Concepts:
///   • A prompt TEMPLATE is reusable code with placeholders — treat prompts like functions.
///   • ZERO-SHOT: just instructions.  FEW-SHOT: show examples of input → output first.
///   • Few-shot is the cheapest way to make output format and labels consistent.
/// </summary>
public static class L03_PromptEngineering
{
    // A prompt template. In bigger apps keep these in files so non-coders can edit them.
    private const string SupportTriageTemplate = """
        Classify the customer message into exactly one category:
        BILLING, BUG, FEATURE_REQUEST, OTHER.
        Reply with only the category name.

        Message: {{message}}
        """;

    public static async Task RunAsync(AiServices ai)
    {
        string[] tickets =
        [
            "I was charged twice this month, please refund me.",
            "The app crashes when I upload a PNG bigger than 5MB.",
            "Would love a dark mode!",
            "Your office dog is very cute.",
        ];

        var deterministic = new ChatOptions { Temperature = 0 };

        // ---- 1) Zero-shot using the template ----
        Ui.Step("Zero-shot (instructions only)");
        foreach (var ticket in tickets)
        {
            string prompt = SupportTriageTemplate.Replace("{{message}}", ticket);
            var r = await ai.Chat.GetResponseAsync(prompt, deterministic);
            Ui.Info($"{r.Text.Trim(),-16} <- {ticket}");
        }

        // ---- 2) Few-shot: teach by example using fake prior turns ----
        Ui.Step("Few-shot (examples shown as previous conversation turns)");
        List<ChatMessage> fewShot =
        [
            new(ChatRole.System, "You classify support tickets. Answer with one label only: BILLING, BUG, FEATURE_REQUEST, OTHER."),
            new(ChatRole.User, "My invoice shows the wrong VAT number."),
            new(ChatRole.Assistant, "BILLING"),
            new(ChatRole.User, "Search returns nothing when I type an emoji."),
            new(ChatRole.Assistant, "BUG"),
            new(ChatRole.User, "Can you add export to Excel?"),
            new(ChatRole.Assistant, "FEATURE_REQUEST"),
        ];

        foreach (var ticket in tickets)
        {
            var r = await ai.Chat.GetResponseAsync([.. fewShot, new ChatMessage(ChatRole.User, ticket)], deterministic);
            Ui.Info($"{r.Text.Trim(),-16} <- {ticket}");
        }

        string custom = Ui.Ask("\nType your own ticket to classify (Enter to skip)", "");
        if (custom.Length > 0)
        {
            var r = await ai.Chat.GetResponseAsync([.. fewShot, new ChatMessage(ChatRole.User, custom)], deterministic);
            Ui.Ai(r.Text.Trim());
        }

        Ui.Dim("\nTry: add a new category like SECURITY and give one example for it.");
    }
}
