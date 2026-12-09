using System.Text;

namespace ItSupport.BuilderReport;

/// <summary>
/// Клиент паттерна Строитель. Читает статьи из TXT-файлов, проверяет хеш-код,
/// создаёт распорядителя с конкретным строителем и сохраняет результаты.
/// </summary>
internal static class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var inputDirectory = ResolveDirectory("input");
        var outputDirectory = ResolveDirectory("output", createIfMissing: true);

        var files = args.Length > 0
            ? args
            : new[]
            {
                Path.Combine(inputDirectory, "article-valid.txt"),
                Path.Combine(inputDirectory, "article-invalid.txt")
            };

        var processed = 0;

        foreach (var file in files)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"Файл не найден: {file}");
                continue;
            }

            ProcessFile(file, outputDirectory);
            processed++;
        }

        if (processed == 0)
        {
            Console.WriteLine("Не найдено ни одного TXT-файла со статьёй.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Обработано файлов: {processed}. Результаты: {outputDirectory}");
    }

    private static void ProcessFile(string path, string outputDirectory)
    {
        Console.WriteLine(new string('=', 70));
        Console.WriteLine($"ИСХОДНЫЙ ФАЙЛ: {Path.GetFileName(path)}");
        Console.WriteLine(new string('=', 70));

        var article = ArticleTxtReader.Read(path);
        var hash = ArticleHashValidator.Validate(article);

        Console.WriteLine($"Заголовок:        {article.Title}");
        Console.WriteLine($"Авторы:           {string.Join("; ", article.Authors)}");
        Console.WriteLine($"Хеш-код в файле:  {hash.ExpectedHash}");
        Console.WriteLine($"Расчётный хеш:    {hash.ActualHash}");
        Console.WriteLine($"Проверка:         {(hash.IsValid ? "хеш-код КОРРЕКТНЫЙ" : "хеш-код НЕКОРРЕКТНЫЙ")}");
        Console.WriteLine();

        var textBuilder = new ArticleTextBuilder();
        var textDirector = new ArticleConversionDirector(textBuilder);
        var textDocument = textDirector.Construct(article, hash);

        var xmlBuilder = new ArticleXmlBuilder();
        var xmlDirector = new ArticleConversionDirector(xmlBuilder);
        var xmlDocument = xmlDirector.Construct(article, hash);

        Console.WriteLine("--- Текстовое представление ---");
        textDocument.Print();

        Console.WriteLine();
        Console.WriteLine("--- XML-представление ---");
        xmlDocument.Print();

        var baseName = Path.GetFileNameWithoutExtension(path);
        var textPath = Path.Combine(outputDirectory, $"{baseName}.txt");
        var xmlPath = Path.Combine(outputDirectory, $"{baseName}.xml");

        File.WriteAllText(textPath, textDocument.Content, Encoding.UTF8);
        File.WriteAllText(xmlPath, xmlDocument.Content, Encoding.UTF8);

        Console.WriteLine();
        Console.WriteLine($"Сохранено: {textPath}");
        Console.WriteLine($"Сохранено: {xmlPath}");
        Console.WriteLine();
    }

    private static string ResolveDirectory(string name, bool createIfMissing = false)
    {
        var candidates = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), name),
            Path.Combine(Directory.GetCurrentDirectory(), "BuilderReport", name),
            Path.Combine(AppContext.BaseDirectory, name),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", name)
        };

        foreach (var candidate in candidates)
        {
            var fullPath = Path.GetFullPath(candidate);

            if (Directory.Exists(fullPath))
            {
                return fullPath;
            }
        }

        if (createIfMissing)
        {
            var projectDirectory = Directory.Exists(
                Path.Combine(Directory.GetCurrentDirectory(), "BuilderReport"))
                ? Path.Combine(Directory.GetCurrentDirectory(), "BuilderReport")
                : Directory.GetCurrentDirectory();

            var outputPath = Path.GetFullPath(Path.Combine(projectDirectory, name));
            Directory.CreateDirectory(outputPath);
            return outputPath;
        }

        throw new DirectoryNotFoundException(
            $"Не удалось найти каталог \"{name}\". " +
            "Запустите программу из корня репозитория или из папки BuilderReport.");
    }
}
