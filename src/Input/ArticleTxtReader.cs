using System.Text;

namespace ItSupport.BuilderReport;

/// <summary>
/// Читает статью из текстового файла. Формат файла:
/// строки "TITLE:", "AUTHORS:", "HASH:", затем строка "---" и текст статьи.
/// </summary>
public static class ArticleTxtReader
{
    private const string Separator = "---";

    public static Article Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Файл статьи не найден: {path}", path);
        }

        var text = File.ReadAllText(path, Encoding.UTF8)
            .Replace("\r\n", "\n")
            .Replace('\r', '\n');

        var lines = text.Split('\n');
        var separatorIndex = Array.FindIndex(lines, line => line.Trim() == Separator);

        if (separatorIndex < 0)
        {
            throw new FormatException(
                $"В файле {Path.GetFileName(path)} нет строки-разделителя \"{Separator}\".");
        }

        var fields = ParseHeader(lines.Take(separatorIndex));

        var title = GetRequired(fields, "TITLE", path);
        var authors = GetRequired(fields, "AUTHORS", path)
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToArray();

        if (authors.Length == 0)
        {
            throw new FormatException($"В файле {Path.GetFileName(path)} не указаны авторы статьи.");
        }

        var hash = GetRequired(fields, "HASH", path);
        var body = string.Join('\n', lines.Skip(separatorIndex + 1)).Trim();

        if (body.Length == 0)
        {
            throw new FormatException($"В файле {Path.GetFileName(path)} отсутствует текст статьи.");
        }

        return new Article(title, authors, body, hash);
    }

    private static Dictionary<string, string> ParseHeader(IEnumerable<string> lines)
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            var colonIndex = line.IndexOf(':');
            if (colonIndex <= 0)
            {
                continue;
            }

            var key = line[..colonIndex].Trim();
            var value = line[(colonIndex + 1)..].Trim();
            fields[key] = value;
        }

        return fields;
    }

    private static string GetRequired(
        IReadOnlyDictionary<string, string> fields,
        string key,
        string path)
    {
        if (!fields.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new FormatException(
                $"В файле {Path.GetFileName(path)} не заполнено поле {key}.");
        }

        return value;
    }
}
