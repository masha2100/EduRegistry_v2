// Services/SentimentService.cs
namespace EduRegistry.API.Services;

public class SentimentService
{
    private static readonly string[] POSITIVE = [
        "відмінно", "чудово", "рекомендую", "корисно",
        "зрозуміло", "практично", "цікаво", "детально",
        "супер", "круто", "дякую", "сподобалось",
        "допомогло", "якісно", "професійно"
    ];

    private static readonly string[] NEGATIVE = [
        "складно", "нудно", "незрозуміло", "погано",
        "розчарований", "марно", "слабко", "не варто",
        "жаль", "важко", "скучно", "поверхово"
    ];

    public double Analyze(IEnumerable<string?> comments)
    {
        var list = comments.Where(c => !string.IsNullOrEmpty(c)).ToList();
        if (!list.Any()) return 0;

        int pos = 0, neg = 0;
        foreach (var comment in list)
        {
            var lower = comment!.ToLower();
            pos += POSITIVE.Count(w => lower.Contains(w));
            neg += NEGATIVE.Count(w => lower.Contains(w));
        }

        int total = pos + neg;
        if (total == 0) return 0;

        return Math.Round((double)(pos - neg) / total, 2);
    }

    public int PositivePct(IEnumerable<string?> comments)
    {
        var score = Analyze(comments);
        return (int)Math.Round((score + 1) / 2.0 * 100);
    }
}