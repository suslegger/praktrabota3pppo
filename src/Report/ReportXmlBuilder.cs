namespace ItSupport.BuilderReport;

/// <summary>
/// Конкретный строитель: собирает XML-представление отчёта.
/// </summary>
public sealed class ReportXmlBuilder : ReportDocumentBuilder
{
    private HashValidationResult? _hash;

    public override void BuildTitle(Report report)
    {
        AppendLine("  <title>" + Escape(report.Title) + "</title>");
    }

    public override void BuildAuthors(Report report)
    {
        AppendLine("  <authors>");

        foreach (var author in report.Authors)
        {
            AppendLine($"    <author>{Escape(author)}</author>");
        }

        AppendLine("  </authors>");
    }

    public override void BuildBody(Report report)
    {
        AppendLine($"  <body>{Escape(report.Body)}</body>");
    }

    public override void BuildHash(Report report, HashValidationResult hash)
    {
        _hash = hash;

        AppendLine("  <hash " +
                   $"expected=\"{Escape(hash.ExpectedHash)}\" " +
                   $"actual=\"{Escape(hash.ActualHash)}\" " +
                   $"valid=\"{hash.IsValid.ToString().ToLowerInvariant()}\" />");
    }

    public override ReportDocument GetResult()
    {
        var xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
                  "<report>\n" +
                  Content +
                  "</report>\n";

        return new ReportDocument("XML", xml, _hash?.IsValid ?? false);
    }

    private static string Escape(string value)
        => value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
}
