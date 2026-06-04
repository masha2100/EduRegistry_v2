namespace EduRegistry.API.Services;

public class ReviewSignalService
{
    private static readonly Dictionary<string, string[]> SIGNALS = new()
    {
        ["practice"]      = ["практика","практичн","проєкт","задач","робиш","реальн","застосовуєш"],
        ["engaging"]      = ["цікаво","захоплюю","не нудно","цікав","динамічн","тримає увагу","живо"],
        ["clear"]         = ["зрозуміло","доступно","з нуля","просто","зрозумів","легко","чітко","ясно"],
        ["career_change"] = ["знайшов роботу","влаштувавс","портфоліо","офер","найняли","перейшов в it"],
        ["deep"]          = ["глибоко","детально","просунут","нюанс","тонкощ","фундаментальн"],
        ["efficient"]     = ["по суті","без води","коротко","конкретно","без зайвого","не затягує"],
        ["good_teacher"]  = ["викладач","пояснює","відповідає","підтримує","досвідчен","живо розповідає"]
    };

    private static readonly Dictionary<string, string> LABELS = new()
    {
        ["practice"]      = "Багато практики",
        ["engaging"]      = "Цікавий контент",
        ["clear"]         = "Зрозумілі пояснення",
        ["career_change"] = "Допомагає знайти роботу",
        ["deep"]          = "Глибоке занурення",
        ["efficient"]     = "Без зайвої води",
        ["good_teacher"]  = "Відмінний викладач"
    };

    // Аналіз тексту коментарів — повертає сигнали 0.0-1.0
    public Dictionary<string, double> AnalyzeCourse(IEnumerable<string?> comments)
    {
        var list   = comments.Where(c => !string.IsNullOrEmpty(c)).ToList();
        var result = new Dictionary<string, double>();

        foreach (var key in SIGNALS.Keys)
            result[key] = 0;

        if (!list.Any()) return result;

        foreach (var (signal, keywords) in SIGNALS)
        {
            int hits = list.Count(comment =>
                keywords.Any(kw => comment!.ToLower().Contains(kw)));
            result[signal] = Math.Round((double)hits / list.Count, 3);
        }

        return result;
    }

    // Збіг між сигналами курсу і потребами студента (0.0-1.0)
    public double MatchScore(
        Dictionary<string, double> signals,
        string? quizStyle,
        string? quizBlocker,
        string? quizGoal)
    {
        double score = 0, maxScore = 0;

        if (quizStyle is "practice" or "mixed")
        { score += signals.GetValueOrDefault("practice") * 0.30; maxScore += 0.30; }

        if (quizStyle == "theory")
        { score += signals.GetValueOrDefault("deep") * 0.30; maxScore += 0.30; }

        if (quizBlocker == "boring")
        { score += signals.GetValueOrDefault("engaging") * 0.25; maxScore += 0.25; }

        if (quizBlocker == "hard")
        { score += signals.GetValueOrDefault("clear") * 0.25; maxScore += 0.25; }

        if (quizBlocker == "no_practice")
        { score += signals.GetValueOrDefault("practice") * 0.25; maxScore += 0.25; }

        if (quizBlocker == "time")
        { score += signals.GetValueOrDefault("efficient") * 0.20; maxScore += 0.20; }

        if (quizGoal == "career")
        { score += signals.GetValueOrDefault("career_change") * 0.25; maxScore += 0.25; }

        if (quizGoal == "upskill")
        { score += signals.GetValueOrDefault("deep") * 0.20; maxScore += 0.20; }

        score    += signals.GetValueOrDefault("good_teacher") * 0.10;
        maxScore += 0.10;

        return maxScore == 0 ? 0 : Math.Round(score / maxScore, 4);
    }

    // Топ сигнали для пояснення рекомендації
    public List<string> TopSignals(Dictionary<string, double> signals) =>
        signals
            .Where(s => s.Value >= 0.3)
            .OrderByDescending(s => s.Value)
            .Take(3)
            .Select(s => LABELS.GetValueOrDefault(s.Key, s.Key))
            .ToList();
}