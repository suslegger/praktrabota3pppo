using System.Text;

namespace ItSupport.BuilderReport;

/// <summary>
/// Абстрактный строитель. Определяет шаги создания документа:
/// заголовок, авторы, текст отчёта и блок проверки хеш-кода.
/// </summary>
public abstract class ReportDocumentBuilder
{
    protected readonly StringBuilder Content = new();

    public abstract void BuildTitle(Report report);

    public abstract void BuildAuthors(Report report);

    public abstract void BuildBody(Report report);

    public abstract void BuildHash(Report report, HashValidationResult hash);

    public abstract ReportDocument GetResult();

    protected void AppendLine(string text = "") => Content.AppendLine(text);
}
