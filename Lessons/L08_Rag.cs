using System.Text;
using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 8 — RAG (Retrieval-Augmented Generation)
///
/// The #1 pattern in real-world AI engineering. Pipeline:
///   INDEX (once):   documents → chunks → embeddings → vector store
///   QUERY (each):   question → embedding → top-K similar chunks → put them in the prompt → answer
///
/// Why: the model doesn't know your private data, and its knowledge is frozen.
/// RAG grounds answers in YOUR documents and lets you cite sources.
/// </summary>
public static class L08_Rag
{
    public static async Task RunAsync(AiServices ai)
    {
        // ---------- 1. INDEX ----------
        Ui.Step("Indexing the Nimbus Robotics handbook");
        var store = new InMemoryVectorStore(ai.Embeddings);
        await store.AddAsync(SampleDocs.Chunks());
        Ui.Info($"Indexed {store.Count} chunks from {SampleDocs.Handbook.Count} documents.");

        // ---------- 2. QUERY loop ----------
        Ui.Dim("Example questions: 'How many vacation days do I get?', 'Can I fly business to Tokyo?',");
        Ui.Dim("'What's the home office budget?', 'What's the capital of France?' (should NOT answer)\n");

        while (true)
        {
            string question = Ui.Ask("Question (empty to exit)");
            if (question.Length == 0) break;

            // 2a. RETRIEVE
            var hits = await store.SearchAsync(question, topK: 3);
            Ui.Dim("Retrieved context:");
            foreach (var h in hits)
                Ui.Dim($"  {h.Score:0.000}  [{h.Entry.Source}] {Truncate(h.Entry.Text, 70)}");

            // 2b. AUGMENT — build a grounded prompt
            var context = new StringBuilder();
            foreach (var h in hits)
                context.AppendLine($"[source: {h.Entry.Source}]\n{h.Entry.Text}\n");

            List<ChatMessage> messages =
            [
                new(ChatRole.System, """
                    You answer employee questions using ONLY the provided context.
                    If the answer is not in the context, say "I don't know based on the handbook."
                    Always cite the source file name in brackets, e.g. [leave-policy.md].
                    """),
                new(ChatRole.User, $"Context:\n{context}\nQuestion: {question}"),
            ];

            // 2c. GENERATE
            Ui.AiInline("Answer: ");
            await foreach (var update in ai.Chat.GetStreamingResponseAsync(messages, new ChatOptions { Temperature = 0 }))
                Ui.AiInline(update.Text);
            Console.WriteLine("\n");
        }

        Ui.Dim("Try: add your own document to SampleDocs.cs, or change topK to 1 and see answers get worse.");
    }

    private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max] + "…";
}
