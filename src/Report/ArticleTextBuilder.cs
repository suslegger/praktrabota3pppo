namespace ItSupport.BuilderReport;

/// <summary>
/// Конкретный строитель: собирает текстовое представление статьи.
/// </summary>
public sealed class ArticleTextBuilder : ArticleDocumentBuilder
{
    private HashValidationResult? _hash;

    public override void BuildTitle(Article article)
    {
        AppendLine(new string('=', 62));
        AppendLine($"СТАТЬЯ: {article.Title}");
        AppendLine(new string('=', 62));
    }

    public override void BuildAuthors(Article article)
    {
        AppendLine($"Авторы: {string.Join("; ", article.Authors)}");
        AppendLine();
    }

    public override void BuildBody(Article article)
    {
        AppendLine("Текст статьи:");
        AppendLine(article.Body);
        AppendLine();
    }

    public override void BuildHash(Article article, HashValidationResult hash)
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

    public override ArticleDocument GetResult()
        => new("TEXT", Content.ToString(), _hash?.IsValid ?? false);
}
