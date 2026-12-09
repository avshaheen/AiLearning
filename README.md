# AI Engineering with .NET — Learning App

A small console app with 9 hands-on lessons covering the core skills of AI engineering in C#.
It's built on **Microsoft.Extensions.AI**, the standard .NET abstraction for LLMs (the
foundation under Semantic Kernel and Microsoft Agent Framework). Think of it as the .NET answer to LangChain basics.

| # | Lesson | You learn |
|---|--------|-----------|
| 1 | First LLM call | `IChatClient`, tokens, latency |
| 2 | Roles, temperature, streaming | System/User/Assistant messages, randomness, streaming UX |
| 3 | Prompt engineering | Prompt templates, zero-shot vs few-shot |
| 4 | Conversation memory | Why LLMs are stateless, chat history, sliding window |
| 5 | Tool calling | Letting the model call your C# methods |
| 6 | Structured output | LLM → strongly typed C# records |
| 7 | Embeddings | Vectors, cosine similarity, semantic search |
| 8 | RAG | Chunk → embed → retrieve → ground answers with citations |
| 9 | Mini agent | Tools + RAG + memory combined |

## 1. Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **One** model provider:

### Option A: Ollama (free, local, no API key). This is the default.
```bash
# install from https://ollama.com, then:
ollama pull llama3.2           # chat model (supports tool calling)
ollama pull nomic-embed-text   # embedding model
```
No configuration needed. The app defaults to `http://localhost:11434/v1`.

### Option B: OpenAI (or any OpenAI-compatible API)
```bash
# macOS / Linux
export AI_ENDPOINT=https://api.openai.com/v1
export AI_API_KEY=sk-...
export AI_CHAT_MODEL=gpt-4o-mini
export AI_EMBED_MODEL=text-embedding-3-small
```
```powershell
# Windows PowerShell
$env:AI_ENDPOINT="https://api.openai.com/v1"
$env:AI_API_KEY="sk-..."
$env:AI_CHAT_MODEL="gpt-4o-mini"
$env:AI_EMBED_MODEL="text-embedding-3-small"
```
The same variables work for LM Studio, Groq, OpenRouter, etc. Just point `AI_ENDPOINT` at them.

## 2. Run
```bash
cd AiLearning
dotnet run
```
Pick a lesson number from the menu.

## 3. Project layout
```
AiLearning/
├── Program.cs                 # menu / lesson runner
├── Core/
│   ├── AiServices.cs          # creates IChatClient + IEmbeddingGenerator (the only provider-specific code)
│   ├── InMemoryVectorStore.cs # a tiny vector DB + cosine similarity
│   ├── SampleDocs.cs          # fictional company handbook used for RAG
│   └── Ui.cs                  # console helpers
└── Lessons/
    └── L01 … L09              # one concept per file, heavily commented
```

## 4. How to study with it
1. Open a lesson file and read the comment at the top.
2. Run it.
3. Do the **"Try:"** exercise printed at the end of each lesson.
4. Break things on purpose: remove the system prompt, set temperature to 2, delete a tool description.

## 5. Extra challenges
- **Lesson 4:** replace trimming with *summarization* of old messages.
- **Lesson 5:** add a real HTTP tool (e.g. a public weather API).
- **Lesson 8:** load `.md`/`.txt` files from a folder instead of `SampleDocs`; add chunk overlap.
- **Lesson 8:** swap `InMemoryVectorStore` for Qdrant or pgvector via `Microsoft.Extensions.VectorData`.
- **Middleware:** add `.UseLogging()` / `.UseOpenTelemetry()` / `.UseDistributedCache()` to `ChatClientBuilder`.
- **Evaluation:** use `Microsoft.Extensions.AI.Evaluation` to score RAG answers for relevance and groundedness.
- **Go further:** rebuild Lesson 9 with **Microsoft Agent Framework** (`Microsoft.Agents.AI`), or expose tools via **MCP**.

## Troubleshooting
- *Connection refused*: Ollama isn't running (`ollama serve`) or `AI_ENDPOINT` is wrong.
- *Model not found*: run `ollama pull <model>` or check the model name.
- *Tool calls / JSON output unreliable*: small local models struggle. Try `qwen2.5:7b`, `llama3.1:8b`, or an OpenAI model.
