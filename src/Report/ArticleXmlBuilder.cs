namespace ItSupport.BuilderReport;

/// <summary>
/// Конкретный строитель: собирает XML-представление статьи.
/// </summary>
public sealed class ArticleXmlBuilder : ArticleDocumentBuilder
{
    private HashValidationResult? _hash;

    public override void BuildTitle(Article article)
    {
        AppendLine("  <title>" + Escape(article.Title) + "</title>");
    }

    public override void BuildAuthors(Article article)
    {
        AppendLine("  <authors>");

        foreach (var author in article.Authors)
        {
            AppendLine($"    <author>{Escape(author)}</author>");
        }

        AppendLine("  </authors>");
    }

    public override void BuildBody(Article article)
    {
        AppendLine($"  <body>{Escape(article.Body)}</body>");
    }

    public override void BuildHash(Article article, HashValidationResult hash)
    {
        _hash = hash;

        AppendLine("  <hash " +
                   $"expected=\"{Escape(hash.ExpectedHash)}\" " +
                   $"actual=\"{Escape(hash.ActualHash)}\" " +
                   $"valid=\"{hash.IsValid.ToString().ToLowerInvariant()}\" />");
    }

    public override ArticleDocument GetResult()
    {
        var xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
                  "<article>\n" +
                  Content +
                  "</article>\n";

        return new ArticleDocument("XML", xml, _hash?.IsValid ?? false);
    }

    private static string Escape(string value)
        => value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
}
