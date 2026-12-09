using System.Security.Cryptography;
using System.Text;

namespace ItSupport.BuilderReport;

/// <summary>Результат проверки хеш-кода статьи.</summary>
public sealed record HashValidationResult(string ExpectedHash, string ActualHash)
{
    public bool IsValid =>
        string.Equals(ExpectedHash, ActualHash, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Считает SHA-256 от канонического представления статьи и сравнивает
/// полученное значение с хеш-кодом, указанным в TXT-файле.
/// </summary>
public static class ArticleHashValidator
{
    public static HashValidationResult Validate(Article article)
        => new(article.ExpectedHash.Trim(), ComputeHash(article));

    /// <summary>
    /// Каноническое представление: заголовок, авторы через "; " и текст статьи.
    /// Переводы строк приводятся к \n, пробелы в конце строк удаляются.
    /// </summary>
    public static string BuildCanonicalText(Article article)
    {
        var authors = string.Join("; ", article.Authors.Select(author => author.Trim()));
        var body = NormalizeBody(article.Body);
        return $"{article.Title.Trim()}\n{authors}\n{body}";
    }

    public static string ComputeHash(Article article)
    {
        var bytes = Encoding.UTF8.GetBytes(BuildCanonicalText(article));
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
