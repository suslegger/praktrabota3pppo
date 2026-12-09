namespace ItSupport.BuilderReport;

/// <summary>
/// Распорядитель (Director). Знает порядок шагов построения документа,
/// но не знает, какое именно представление собирает конкретный строитель.
/// </summary>
public sealed class ArticleConversionDirector
{
    private readonly ArticleDocumentBuilder _builder;

    public ArticleConversionDirector(ArticleDocumentBuilder builder)
    {
        _builder = builder;
    }

    public ArticleDocument Construct(Article article, HashValidationResult hash)
    {
        _builder.BuildTitle(article);
        _builder.BuildAuthors(article);
        _builder.BuildBody(article);
        _builder.BuildHash(article, hash);

        return _builder.GetResult();
    }
}
