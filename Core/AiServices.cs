using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace AiLearning.Core;

/// <summary>
/// Creates the two building blocks every AI app needs:
///   - IChatClient: talk to a language model
///   - IEmbeddingGenerator: turn text into vectors (for search / RAG)
///
/// Because we code against these *interfaces* (from Microsoft.Extensions.AI),
/// swapping OpenAI for Ollama, Azure OpenAI, etc. only changes this one file.
/// </summary>
public sealed class AiServices
{
    public required IChatClient Chat { get; init; }
    public required IEmbeddingGenerator<string, Embedding<float>> Embeddings { get; init; }
    public required string Description { get; init; }

    public static AiServices FromEnvironment()
    {
        // Defaults target a local Ollama server (free, no API key needed).
        string endpoint   = Env("AI_ENDPOINT",    "http://localhost:11434/v1");
        string apiKey     = Env("AI_API_KEY",     "ollama"); // Ollama ignores the key
        string chatModel  = Env("AI_CHAT_MODEL",  "llama3.2");
        string embedModel = Env("AI_EMBED_MODEL", "nomic-embed-text");

        var client = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) });

        return new AiServices
        {
            Chat = client.GetChatClient(chatModel).AsIChatClient(),
            Embeddings = client.GetEmbeddingClient(embedModel).AsIEmbeddingGenerator(),
            Description = $"{endpoint}  |  chat: {chatModel}  |  embeddings: {embedModel}",
        };
    }

    private static string Env(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } v ? v : fallback;
}
