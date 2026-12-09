namespace ItSupport.BuilderReport;

/// <summary>
/// Отчет, прочитанный из TXT-файла: заголовок, авторы, текст и хеш-код.
/// Хеш-код хранится в файле и проверяется перед преобразованием.
/// </summary>
public sealed record Report(
    string Title,
    IReadOnlyList<string> Authors,
    string Body,
    string ExpectedHash);
