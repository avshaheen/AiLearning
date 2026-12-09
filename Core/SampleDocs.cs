namespace AiLearning.Core;

/// <summary>
/// A fake employee handbook for a fictional company. The model has never seen this,
/// so it can only answer questions about it via RAG — perfect for learning.
/// </summary>
public static class SampleDocs
{
    public static readonly Dictionary<string, string> Handbook = new()
    {
        ["leave-policy.md"] = """
            Employees at Nimbus Robotics receive 24 days of paid annual leave per year.
            Unused leave of up to 5 days can be carried over to the next year; anything above that expires on March 31.

            Sick leave is unlimited but any absence longer than 3 consecutive days requires a doctor's note.

            Parental leave is 16 weeks fully paid for all parents, which can be taken any time within the child's first year.
            """,

        ["remote-work.md"] = """
            Nimbus Robotics is hybrid. Engineers must be in the office on Tuesdays and Thursdays.
            The other days can be worked from anywhere within the same time zone as their team.

            Each employee gets a one-time home office budget of 800 USD for a desk, chair, or monitor.
            Receipts must be submitted through the Expenso portal within 30 days of purchase.
            """,

        ["expenses.md"] = """
            Travel must be booked through the internal travel desk at least 14 days in advance.
            Economy class is required for flights under 6 hours; business class is allowed for longer flights.

            The daily meal allowance while travelling is 60 USD. Alcohol is never reimbursed.
            Team dinners need approval from a director when the total exceeds 500 USD.
            """,

        ["it-security.md"] = """
            Laptops must use full-disk encryption and lock automatically after 5 minutes of inactivity.
            Passwords must be at least 14 characters, and multi-factor authentication is mandatory for every system.

            Lost or stolen devices must be reported to security@nimbus.example within 1 hour.
            Never paste customer data or source code into public AI tools; use the approved internal assistant instead.
            """,
    };

    /// <summary>
    /// Chunking: split documents into small pieces so retrieval returns focused text.
    /// Here we split on blank lines (paragraphs). Real systems use token-based chunks with overlap.
    /// </summary>
    public static IEnumerable<(string Source, string Text)> Chunks() =>
        from doc in Handbook
        from para in doc.Value.Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        select (doc.Key, para.ReplaceLineEndings(" "));
}
