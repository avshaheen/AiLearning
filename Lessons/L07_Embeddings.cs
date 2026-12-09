using AiLearning.Core;
using Microsoft.Extensions.AI;

namespace AiLearning.Lessons;

/// <summary>
/// LESSON 7 — Embeddings & semantic similarity
///
/// Concepts:
///   • An embedding turns text into a vector (list of numbers) that captures MEANING.
///   • Similar meaning → vectors point in a similar direction → high cosine similarity.
///   • This powers semantic search, recommendations, clustering, de-duplication and RAG.
/// </summary>
public static class L07_Embeddings
{
    public static async Task RunAsync(AiServices ai)
    {
        string[] sentences =
        [
            "How do I reset my password?",
            "I forgot my login credentials.",
            "What is the refund policy?",
            "Can I get my money back?",
            "The cat is sleeping on the sofa.",
        ];

        Ui.Step("Generating embeddings (one batch call)...");
        GeneratedEmbeddings<Embedding<float>> embeddings = await ai.Embeddings.GenerateAsync(sentences);

        float[] first = embeddings[0].Vector.ToArray();
        Ui.Info($"Each sentence became a vector of {first.Length} numbers.");
        Ui.Dim($"First 8 values of sentence 1: [{string.Join(", ", first.Take(8).Select(v => v.ToString("0.000")))}, ...]");

        Ui.Step("Cosine similarity matrix (1.00 = identical meaning)");
        Console.Write(new string(' ', 6));
        for (int j = 0; j < sentences.Length; j++) Console.Write($"  S{j + 1}  ");
        Console.WriteLine();

        for (int i = 0; i < sentences.Length; i++)
        {
            Console.Write($"S{i + 1}    ");
            for (int j = 0; j < sentences.Length; j++)
            {
                double sim = VectorMath.CosineSimilarity(embeddings[i].Vector.Span, embeddings[j].Vector.Span);
                var old = Console.ForegroundColor;
                Console.ForegroundColor = i == j ? ConsoleColor.DarkGray : sim > 0.7 ? ConsoleColor.Green : ConsoleColor.Gray;
                Console.Write($" {sim:0.00} ");
                Console.ForegroundColor = old;
            }
            Console.WriteLine($"  {sentences[i]}");
        }

        Ui.Info("\nNotice: S1/S2 share almost no words but are close in meaning. That's the magic.");

        Ui.Step("Semantic search: type a query, we'll find the closest sentence");
        string query = Ui.Ask("Query", "I want a refund");
        var queryVector = await ai.Embeddings.GenerateVectorAsync(query);
        var best = sentences
            .Select((s, i) => (s, score: VectorMath.CosineSimilarity(queryVector.Span, embeddings[i].Vector.Span)))
            .OrderByDescending(x => x.score)
            .ToList();
        foreach (var (s, score) in best) Ui.Info($"  {score:0.000}  {s}");

        Ui.Dim("\nNote: absolute scores differ between models; compare scores, don't hard-code thresholds blindly.");
    }
}
