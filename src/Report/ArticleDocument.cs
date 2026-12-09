namespace ItSupport.BuilderReport;

/// <summary>
/// Продукт строителя: готовое представление статьи в выбранном формате.
/// Содержит формат, текст документа и признак корректности хеш-кода.
/// </summary>
public sealed class ArticleDocument
{
    public string Format { get; }

    public string Content { get; }

    public bool HashIsValid { get; }

    public ArticleDocument(string format, string content, bool hashIsValid)
    {
        Format = format;
        Content = content;
        HashIsValid = hashIsValid;
    }

    public void Print()
    {
        Console.WriteLine(Content);
    }
}
