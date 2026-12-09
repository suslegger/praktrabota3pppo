# Практическая работа № 5. Паттерн «Строитель» (Builder)

Консольное приложение преобразует отчёт из текстового файла формата TXT
в XML-документ и проверяет корректность хеш-кода отчёта. Тема отчёта —
отчёт об инциденте в интеллектуальной платформе сопровождения
ИТ-инфраструктуры.

## Что делает программа

1. Читает TXT-файл отчёта. Формат файла:

   ```text
   TITLE: заголовок отчёта
   AUTHORS: Фамилия И.О.; Фамилия И.О.
   HASH: sha256-хеш отчёта
   ---
   текст отчёта
   ```

2. Считает SHA-256 от канонического представления отчёта
   (заголовок + авторы + текст) и сравнивает с `HASH` из файла.
3. Создаёт распорядителя `ReportConversionDirector` с конкретным строителем.
4. Последовательно выполняет шаги построения:
   - заголовок;
   - авторы;
   - текст отчёта;
   - блок проверки хеш-кода.
5. Получает готовый продукт `ReportDocument`:
   - в текстовом виде (`ReportTextBuilder`);
   - в XML-виде (`ReportXmlBuilder`).
6. Выводит оба представления в консоль и сохраняет их в папку `output/`.

Демонстрационные файлы:

- `input/report-valid.txt` — хеш-код корректен;
- `input/report-invalid.txt` — текст изменён, хеш-код не совпадает.

Для невалидного файла программа не скрывает ошибку: документ всё равно
строится, но в текстовом отчёте выводится «НЕКОРРЕКТНЫЙ», а в XML —
`valid="false"` и расчётный хеш.

## Запуск

Из корня репозитория:

```powershell
dotnet run --project .\src\ItSupport.BuilderReport.csproj
```

Можно передать свой TXT-файл:

```powershell
dotnet run --project .\src\ItSupport.BuilderReport.csproj -- .\input\report-valid.txt
```

После запуска создаются:

- `output/report-valid.txt` — текстовое представление;
- `output/report-valid.xml` — XML-представление;
- `output/report-invalid.txt` — отчёт с сообщением о неверном хеше;
- `output/report-invalid.xml` — XML с `valid="false"`.

## Участники паттерна

| Роль | Класс | Назначение |
|---|---|---|
| Product | `ReportDocument` | готовый документ: формат, содержимое, признак валидности хеша |
| Builder | `ReportDocumentBuilder` | абстрактные шаги построения документа |
| ConcreteBuilder | `ReportTextBuilder` | собирает текстовое представление |
| ConcreteBuilder | `ReportXmlBuilder` | собирает XML-представление |
| Director | `ReportConversionDirector` | задаёт порядок шагов построения |
| Client | `Program` | читает файл, проверяет хеш и запускает директора |

## Проверка хеш-кода

Хеш считается по строке:

```text
<заголовок>\n<авторы через "; ">\n<текст отчёта>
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
   └── builder-class-diagram.drawio.svg
input/
   ├── report-valid.txt
   └── report-invalid.txt
src/
   ├── Domain/
   │   └── Report.cs                 # отчёт, прочитанный из TXT
   ├── Input/
   │   └── ReportTxtReader.cs        # разбор TXT-файла
   ├── Services/
   │   └── ReportHashValidator.cs    # SHA-256 и проверка хеша
   ├── Report/
   │   ├── ReportDocument.cs         # продукт
   │   ├── ReportDocumentBuilder.cs  # абстрактный строитель
   │   ├── ReportTextBuilder.cs      # текстовый строитель
   │   ├── ReportXmlBuilder.cs       # XML-строитель
   │   └── ReportConversionDirector.cs # распорядитель
   ├── Program.cs                     # клиент
   └── ItSupport.BuilderReport.csproj
```

## Диаграмма классов

Диаграмма построена для паттерна Строитель и находится в папке `diagram/`:

- `builder-class-diagram.drawio` — редактируемый файл draw.io;
- `builder-class-diagram.drawio.svg` — векторное изображение;

На диаграмме показаны `Program` (Client), `ReportConversionDirector`
(Director), `ReportDocumentBuilder` (Builder), два конкретных строителя,
продукт `ReportDocument`, входная модель `Report`, читатель TXT
`ReportTxtReader` и проверка хеша `ReportHashValidator`.
