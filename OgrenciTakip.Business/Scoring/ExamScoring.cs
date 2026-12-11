namespace OgrenciTakip.Business.Scoring;

// Strateji Deseni (Strategy Pattern): Sınav türüne göre net hesaplama sözleşmesi.
public interface IExamScoringStrategy
{
    string ExamType { get; }
    string RuleDescription { get; }
    double CalculateNet(int correct, int wrong);
}

public sealed class FourWrongOneRightStrategy : IExamScoringStrategy
{
    public FourWrongOneRightStrategy(string examType) => ExamType = examType;
    public string ExamType { get; }
    public string RuleDescription => "4 yanlış 1 doğruyu götürür";
    public double CalculateNet(int correct, int wrong) => Math.Round(correct - (wrong / 4.0), 2);
}

public sealed class ThreeWrongOneRightStrategy : IExamScoringStrategy
{
    public string ExamType => "LGS";
    public string RuleDescription => "3 yanlış 1 doğruyu götürür";
    public double CalculateNet(int correct, int wrong) => Math.Round(correct - (wrong / 3.0), 2);
}

public sealed class NoPenaltyStrategy : IExamScoringStrategy
{
    public string ExamType => "Klasik";
    public string RuleDescription => "Yanlış doğruyu götürmez";
    public double CalculateNet(int correct, int wrong) => correct;
}

public static class ExamScoringFactory
{
    private static readonly Dictionary<string, IExamScoringStrategy> Strategies =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["TYT"] = new FourWrongOneRightStrategy("TYT"),
            ["AYT"] = new FourWrongOneRightStrategy("AYT"),
            ["LGS"] = new ThreeWrongOneRightStrategy(),
            ["Klasik"] = new NoPenaltyStrategy()
        };

    public static IReadOnlyList<IExamScoringStrategy> All => Strategies.Values.ToList();

    public static IExamScoringStrategy Resolve(string examType)
        => Strategies.TryGetValue(examType ?? "TYT", out var s) ? s : Strategies["TYT"];
}
