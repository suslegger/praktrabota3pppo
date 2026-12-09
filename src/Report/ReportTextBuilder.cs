namespace ItSupport.BuilderReport;

/// <summary>
/// Конкретный строитель: собирает текстовое представление отчёта.
/// </summary>
public sealed class ReportTextBuilder : ReportDocumentBuilder
{
    private HashValidationResult? _hash;

    public override void BuildTitle(Report report)
    {
        AppendLine(new string('=', 62));
        AppendLine($"ОТЧЕТ: {report.Title}");
        AppendLine(new string('=', 62));
    }

    public override void BuildAuthors(Report report)
    {
        AppendLine($"Авторы: {string.Join("; ", report.Authors)}");
        AppendLine();
    }

    public override void BuildBody(Report report)
    {
        AppendLine("Текст отчёта:");
        AppendLine(report.Body);
        AppendLine();
    }

    public override void BuildHash(Report report, HashValidationResult hash)
    {
        _hash = hash;

        AppendLine(new string('-', 62));
        AppendLine($"Хеш-код (SHA-256): {hash.ExpectedHash}");
        AppendLine($"Проверка хеш-кода: {(hash.IsValid ? "корректный" : "НЕКОРРЕКТНЫЙ")}");

        if (!hash.IsValid)
        {
            AppendLine($"Расчётный хеш:    {hash.ActualHash}");
        }
    }

    public override ReportDocument GetResult()
        => new("TEXT", Content.ToString(), _hash?.IsValid ?? false);
}
