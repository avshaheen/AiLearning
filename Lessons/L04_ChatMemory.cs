using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 4 — Conversation memory
///
/// Concepts:
///   • LLMs are STATELESS. They remember nothing between calls.
///   • "Memory" = you resend the whole conversation every time.
///   • History grows → more tokens → more cost. So we trim old messages (a sliding window).
/// </summary>
public static class L04_ChatMemory
{
    private const int MaxMessagesToKeep = 10; // excluding the system prompt

    public static async Task RunAsync(AiServices ai)
    {
        var system = new ChatMessage(ChatRole.System, "You are a friendly tutor for C# developers learning AI. Keep answers short.");
        List<ChatMessage> history = [system];

        Ui.Info("Chat with memory. Tell it your name, then ask 'what's my name?'.");
        Ui.Dim("Commands: /forget = clear memory, /history = show what is sent, empty line = exit.\n");

        while (true)
        {
            string input = Ui.Ask("You");
            if (input.Length == 0) break;

            if (input == "/forget") { history = [system]; Ui.Dim("(memory cleared)"); continue; }
            if (input == "/history")
            {
                foreach (var m in history) Ui.Dim($"[{m.Role}] {m.Text}");
                continue;
            }

            history.Add(new ChatMessage(ChatRole.User, input));

            Ui.AiInline("AI: ");
            var updates = new List<ChatResponseUpdate>();
            await foreach (var update in ai.Chat.GetStreamingResponseAsync(history))
            {
                Ui.AiInline(update.Text);
                updates.Add(update);
            }
            Console.WriteLine();

            // Save the assistant's reply so the next turn "remembers" it.
            history.AddMessages(updates);

            // Sliding window: keep the system prompt + the last N messages.
            if (history.Count > MaxMessagesToKeep + 1)
            {
                history = [system, .. history.Skip(history.Count - MaxMessagesToKeep)];
                Ui.Dim($"(trimmed history to last {MaxMessagesToKeep} messages)");
            }
        }

        Ui.Dim("\nTry: set MaxMessagesToKeep = 2 and see the model 'forget' your name.");
        Ui.Dim("Advanced: instead of dropping old messages, ask the LLM to SUMMARIZE them into one message.");
    }
}
