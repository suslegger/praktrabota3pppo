using System.Text;

namespace ItSupport.BuilderReport;

/// <summary>
/// Абстрактный строитель. Определяет шаги создания документа:
/// заголовок, авторы, текст статьи и блок проверки хеш-кода.
/// </summary>
public abstract class ArticleDocumentBuilder
{
    protected readonly StringBuilder Content = new();

    public abstract void BuildTitle(Article article);

    public abstract void BuildAuthors(Article article);

    public abstract void BuildBody(Article article);

    public abstract void BuildHash(Article article, HashValidationResult hash);

    public abstract ArticleDocument GetResult();

    protected void AppendLine(string text = "") => Content.AppendLine(text);
}
