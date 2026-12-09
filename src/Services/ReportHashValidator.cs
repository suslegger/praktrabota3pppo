using System.Security.Cryptography;
using System.Text;

namespace ItSupport.BuilderReport;

/// <summary>Результат проверки хеш-кода отчёта.</summary>
public sealed record HashValidationResult(string ExpectedHash, string ActualHash)
{
    public bool IsValid =>
        string.Equals(ExpectedHash, ActualHash, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Считает SHA-256 от канонического представления отчёта и сравнивает
/// полученное значение с хеш-кодом, указанным в TXT-файле.
/// </summary>
public static class ReportHashValidator
{
    public static HashValidationResult Validate(Report report)
        => new(report.ExpectedHash.Trim(), ComputeHash(report));

    /// <summary>
    /// Каноническое представление: заголовок, авторы через "; " и текст отчёта.
    /// Переводы строк приводятся к \n, пробелы в конце строк удаляются.
    /// </summary>
    public static string BuildCanonicalText(Report report)
    {
        var authors = string.Join("; ", report.Authors.Select(author => author.Trim()));
        var body = NormalizeBody(report.Body);
        return $"{report.Title.Trim()}\n{authors}\n{body}";
    }

    public static string ComputeHash(Report report)
    {
        var bytes = Encoding.UTF8.GetBytes(BuildCanonicalText(report));
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }

    private static string NormalizeBody(string body)
    {
        var normalized = body
            .Replace("\r\n", "\n")
            .Replace('\r', '\n');

        var lines = normalized.Split('\n').Select(line => line.TrimEnd());
        return string.Join('\n', lines).Trim();
    }
}
