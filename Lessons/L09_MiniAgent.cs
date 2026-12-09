using System.ComponentModel;
using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 9 — Capstone: a mini agent
///
/// An "agent" is just: LLM + tools + memory + a loop.
/// Here RAG becomes a TOOL — the model decides when it needs to search the handbook,
/// when to calculate, and when it can just answer. Everything from lessons 2–8 combined.
/// </summary>
public static class L09_MiniAgent
{
    public static async Task RunAsync(AiServices ai)
    {
        var store = new InMemoryVectorStore(ai.Embeddings);
        await store.AddAsync(SampleDocs.Chunks());

        // Tools can be lambdas that capture state (here: the vector store).
        AIFunction searchHandbook = AIFunctionFactory.Create(
            [Description("Searches the Nimbus Robotics employee handbook. Use for any company policy question.")]
            async ([Description("What to search for")] string query) =>
            {
                Ui.Dim($"   ⚙ search_handbook(\"{query}\")");
                var hits = await store.SearchAsync(query, topK: 3);
                return string.Join("\n\n", hits.Select(h => $"[{h.Entry.Source}] {h.Entry.Text}"));
            },
            "search_handbook");

        AIFunction calculate = AIFunctionFactory.Create(
            [Description("Evaluates a basic arithmetic expression such as '24 - 5 + 3' or '60 * 4'.")]
            ([Description("Arithmetic expression")] string expression) =>
            {
                Ui.Dim($"   ⚙ calculate(\"{expression}\")");
                try { return Convert.ToString(new System.Data.DataTable().Compute(expression, null)) ?? "error"; }
                catch (Exception ex) { return $"error: {ex.Message}"; }
            },
            "calculate");

        IChatClient agent = new ChatClientBuilder(ai.Chat)
            .UseFunctionInvocation()
            .Build();

        var options = new ChatOptions { Tools = [searchHandbook, calculate], Temperature = 0.2f };

        List<ChatMessage> history =
        [
            new(ChatRole.System, """
                You are the Nimbus Robotics HR assistant.
                - For company policy questions, ALWAYS call search_handbook first; never guess policies.
                - For any arithmetic, call calculate.
                - Cite sources like [expenses.md]. Be concise and friendly.
                """),
        ];

        Ui.Info("Chat with the HR agent. Try a multi-step question:");
        Ui.Dim("  'I'm flying 4 days to a conference. What's my total meal allowance, and can I fly business on a 7h flight?'");
        Ui.Dim("  then follow up: 'and if I extend by 2 days?'   (tests memory)\n");

        while (true)
        {
            string input = Ui.Ask("You (empty to exit)");
            if (input.Length == 0) break;

            history.Add(new ChatMessage(ChatRole.User, input));
            var response = await agent.GetResponseAsync(history, options);
            history.AddMessages(response); // includes tool calls + results, so the agent remembers them too

            Ui.Ai($"Agent: {response.Text}\n");
        }

        Ui.Dim("Next steps: Microsoft Agent Framework (Microsoft.Agents.AI) builds on these same IChatClient");
        Ui.Dim("abstractions and adds multi-agent workflows, persistent threads, and MCP tool servers.");
    }
}
