using Microsoft.Extensions.AI;

namespace AiLearning.Core;

/// <summary>
/// The simplest possible vector database: a list of (text, vector) pairs
/// searched by cosine similarity. Real apps use Qdrant, Azure AI Search,
/// pgvector, etc. (see Microsoft.Extensions.VectorData) — but the idea is identical.
/// </summary>
public sealed class InMemoryVectorStore(IEmbeddingGenerator<string, Embedding<float>> embedder)
{
    public sealed record Entry(string Source, string Text, ReadOnlyMemory<float> Vector);
    public sealed record Hit(Entry Entry, double Score);

    private readonly List<Entry> _entries = [];

    public int Count => _entries.Count;

    /// <summary>Embed many chunks in one batch call (cheaper and faster than one-by-one).</summary>
    public async Task AddAsync(IEnumerable<(string Source, string Text)> chunks)
    {
        var list = chunks.ToList();
        var embeddings = await embedder.GenerateAsync(list.Select(c => c.Text));
        for (int i = 0; i < list.Count; i++)
            _entries.Add(new Entry(list[i].Source, list[i].Text, embeddings[i].Vector));
    }

    public async Task<List<Hit>> SearchAsync(string query, int topK = 3)
    {
        var queryVector = await embedder.GenerateVectorAsync(query);
        return _entries
            .Select(e => new Hit(e, VectorMath.CosineSimilarity(queryVector.Span, e.Vector.Span)))
            .OrderByDescending(h => h.Score)
            .Take(topK)
            .ToList();
    }
}

public static class VectorMath
{
    /// <summary>
    /// cos(θ) = (a·b) / (|a| * |b|).  1.0 = same direction (same meaning), ~0 = unrelated.
    /// Written by hand on purpose — in production use System.Numerics.Tensors.TensorPrimitives.
    /// </summary>
    public static double CosineSimilarity(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        double dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot   += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
