namespace ItSupport.BuilderReport;

/// <summary>
/// Распорядитель (Director). Знает порядок шагов построения документа,
/// но не знает, какое именно представление собирает конкретный строитель.
/// </summary>
public sealed class ReportConversionDirector
{
    private readonly ReportDocumentBuilder _builder;

    public ReportConversionDirector(ReportDocumentBuilder builder)
    {
        _builder = builder;
    }

    public ReportDocument Construct(Report report, HashValidationResult hash)
    {
        _builder.BuildTitle(report);
        _builder.BuildAuthors(report);
        _builder.BuildBody(report);
        _builder.BuildHash(report, hash);

        return _builder.GetResult();
    }
}
