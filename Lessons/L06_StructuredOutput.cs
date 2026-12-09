using System.ComponentModel;
using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 6 — Structured output
///
/// Concepts:
///   • Free text is hard for code to use. You usually want typed data.
///   • GetResponseAsync&lt;T&gt;() generates a JSON schema from your C# type,
///     asks the model to follow it, and deserializes the result for you.
///   • This turns an LLM into a "smart parser": emails → orders, CVs → candidates, etc.
/// </summary>
public static class L06_StructuredOutput
{
    public enum Priority { Low, Medium, High, Urgent }

    [Description("A support ticket extracted from a customer email")]
    public sealed record Ticket(
        [property: Description("Customer's full name")] string CustomerName,
        [property: Description("Product the customer is talking about")] string Product,
        Priority Priority,
        [property: Description("One-sentence summary of the problem")] string Summary,
        [property: Description("Concrete next actions for the support agent")] string[] NextSteps,
        bool WantsRefund);

    private const string SampleEmail = """
        Hi team,
        This is Fatima Al Mansoori. My SmartThermo X2 stopped connecting to Wi-Fi after yesterday's update,
        and my house is freezing! I've already restarted it three times. If this isn't fixed by tomorrow
        I'd like my money back. Order #A-7781.
        Thanks
        """;

    public static async Task RunAsync(AiServices ai)
    {
        Ui.Info("Input email:");
        Ui.Dim(SampleEmail);

        Ui.Step("Extracting a strongly-typed Ticket...");
        ChatResponse<Ticket> response = await ai.Chat.GetResponseAsync<Ticket>(
            $"Extract a support ticket from this email:\n\n{SampleEmail}",
            new ChatOptions { Temperature = 0 });

        if (!response.TryGetResult(out Ticket? ticket))
        {
            Ui.Error("Model did not return valid JSON. Raw output:");
            Ui.Dim(response.Text);
            Ui.Dim("Small local models sometimes struggle here — try a bigger model.");
            return;
        }

        // From here on it's just normal C#: if/switch/LINQ on real properties.
        Ui.Ai($"Customer : {ticket.CustomerName}");
        Ui.Ai($"Product  : {ticket.Product}");
        Ui.Ai($"Priority : {ticket.Priority}");
        Ui.Ai($"Summary  : {ticket.Summary}");
        Ui.Ai($"Refund?  : {ticket.WantsRefund}");
        Ui.Ai("Next steps:");
        foreach (var s in ticket.NextSteps) Ui.Ai($"  - {s}");

        if (ticket.Priority >= Priority.High)
            Ui.Step("Code decision: paging the on-call engineer (because Priority >= High)");

        Ui.Dim("\nTry: add an `OrderNumber` property to the record — no prompt change needed.");
    }
}
