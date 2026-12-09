# Практическая работа № 5. Паттерн «Строитель» (Builder)

Консольное приложение преобразует статью из текстового файла формата TXT
в XML-документ и проверяет корректность хеш-кода статьи. Тема статьи —
отчёт об инциденте в интеллектуальной платформе сопровождения
ИТ-инфраструктуры.

## Что делает программа

1. Читает TXT-файл статьи. Формат файла:

   ```text
   TITLE: заголовок статьи
   AUTHORS: Фамилия И.О.; Фамилия И.О.
   HASH: sha256-хеш статьи
   ---
   текст статьи
   ```

2. Считает SHA-256 от канонического представления статьи
   (заголовок + авторы + текст) и сравнивает с `HASH` из файла.
3. Создаёт распорядителя `ArticleConversionDirector` с конкретным строителем.
4. Последовательно выполняет шаги построения:
   - заголовок;
   - авторы;
   - текст статьи;
   - блок проверки хеш-кода.
5. Получает готовый продукт `ArticleDocument`:
   - в текстовом виде (`ArticleTextBuilder`);
   - в XML-виде (`ArticleXmlBuilder`).
6. Выводит оба представления в консоль и сохраняет их в папку `output/`.

Демонстрационные файлы:

- `input/article-valid.txt` — хеш-код корректен;
- `input/article-invalid.txt` — текст изменён, хеш-код не совпадает.

Для невалидного файла программа не скрывает ошибку: документ всё равно
строится, но в текстовом отчёте выводится «НЕКОРРЕКТНЫЙ», а в XML —
`valid="false"` и расчётный хеш.

## Запуск

Из корня репозитория:

```powershell
dotnet run --project .\BuilderReport\src\ItSupport.BuilderReport.csproj
```

Можно передать свой TXT-файл:

```powershell
dotnet run --project .\BuilderReport\src\ItSupport.BuilderReport.csproj -- .\BuilderReport\input\article-valid.txt
```

После запуска создаются:

- `output/article-valid.txt` — текстовое представление;
- `output/article-valid.xml` — XML-представление;
- `output/article-invalid.txt` — отчёт с сообщением о неверном хеше;
- `output/article-invalid.xml` — XML с `valid="false"`.

## Участники паттерна

| Роль | Класс | Назначение |
|---|---|---|
| Product | `ArticleDocument` | готовый документ: формат, содержимое, признак валидности хеша |
| Builder | `ArticleDocumentBuilder` | абстрактные шаги построения документа |
| ConcreteBuilder | `ArticleTextBuilder` | собирает текстовое представление |
| ConcreteBuilder | `ArticleXmlBuilder` | собирает XML-представление |
| Director | `ArticleConversionDirector` | задаёт порядок шагов построения |
| Client | `Program` | читает файл, проверяет хеш и запускает директора |

## Проверка хеш-кода

Хеш считается по строке:

```text
<заголовок>\n<авторы через "; ">\n<текст статьи>
```

Перед вычислением:

- переводы строк приводятся к `\n`;
- пробелы в конце строк удаляются;
- заголовок, авторы и текст обрезаются по краям.

Используется SHA-256, результат записывается в hexadecimal в нижнем регистре.
Сравнение выполняется без учёта регистра.

## Структура

```text
README.md
diagram/
   ├── builder-class-diagram.drawio
   ├── builder-class-diagram.drawio.svg
   └── builder-class-diagram.drawio.png
input/
   ├── article-valid.txt
   └── article-invalid.txt
src/
   ├── Domain/
   │   └── Article.cs                 # статья, прочитанная из TXT
   ├── Input/
   │   └── ArticleTxtReader.cs        # разбор TXT-файла
   ├── Services/
   │   └── ArticleHashValidator.cs    # SHA-256 и проверка хеша
   ├── Report/
   │   ├── ArticleDocument.cs         # продукт
   │   ├── ArticleDocumentBuilder.cs  # абстрактный строитель
   │   ├── ArticleTextBuilder.cs      # текстовый строитель
   │   ├── ArticleXmlBuilder.cs       # XML-строитель
   │   └── ArticleConversionDirector.cs # распорядитель
   ├── Program.cs                     # клиент
   └── ItSupport.BuilderReport.csproj
```

## Диаграмма классов

Диаграмма построена для паттерна Строитель и находится в папке `diagram/`:

- `builder-class-diagram.drawio` — редактируемый файл draw.io;
- `builder-class-diagram.drawio.svg` — векторное изображение;
- `builder-class-diagram.drawio.png` — растровое изображение для отчёта.

На диаграмме показаны `Program` (Client), `ArticleConversionDirector`
(Director), `ArticleDocumentBuilder` (Builder), два конкретных строителя,
продукт `ArticleDocument`, входная модель `Article`, читатель TXT
`ArticleTxtReader` и проверка хеша `ArticleHashValidator`.
