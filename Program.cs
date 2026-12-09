using AiLearning.Core;
using AiLearning.Lessons;

// ------------------------------------------------------------
//  AI Engineering with .NET — a hands-on lesson runner
//  Each lesson is a small, self-contained file in /Lessons.
//  Read the file, run the lesson, then tweak the code.
// ------------------------------------------------------------

var ai = AiServices.FromEnvironment();

var lessons = new (string Title, Func<AiServices, Task> Run)[]
{
    ("Your first LLM call",                 L01_FirstChat.RunAsync),
    ("System prompts, temperature, streaming", L02_StreamingAndRoles.RunAsync),
    ("Prompt engineering: templates & few-shot", L03_PromptEngineering.RunAsync),
    ("Conversation memory (chat history)",  L04_ChatMemory.RunAsync),
    ("Tool / function calling",             L05_ToolCalling.RunAsync),
    ("Structured output (JSON -> C# types)", L06_StructuredOutput.RunAsync),
    ("Embeddings & semantic similarity",    L07_Embeddings.RunAsync),
    ("RAG: answer from your own documents", L08_Rag.RunAsync),
    ("Capstone: a mini agent (tools + RAG + memory)", L09_MiniAgent.RunAsync),
};

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Ui.Header("AI Engineering with .NET");
    Console.WriteLine($"Provider: {ai.Description}\n");
    for (int i = 0; i < lessons.Length; i++)
        Console.WriteLine($"  {i + 1}. {lessons[i].Title}");
    Console.WriteLine("  0. Exit\n");

    var choice = Ui.Ask("Pick a lesson");
    if (choice is "0" or "q" or "exit") break;

    if (int.TryParse(choice, out int n) && n >= 1 && n <= lessons.Length)
    {
        Ui.Header($"Lesson {n}: {lessons[n - 1].Title}");
        try
        {
            await lessons[n - 1].Run(ai);
        }
        catch (Exception ex)
        {
            Ui.Error($"Lesson failed: {ex.Message}");
            Ui.Dim("Check that your model server is running and the env vars in README.md are set.");
        }
        Ui.Ask("\nPress Enter to return to the menu");
    }
}
