using System.Text;
using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport;

/// <summary>
/// Консольный клиент паттерна «Состояние». Работает только с SupportTicket:
/// вызывает его события и не знает, какой конкретный класс состояния их обрабатывает.
/// </summary>
public sealed class ConsoleUi
{
    private readonly InventoryService _inventory;
    private readonly IRoutePlanner _routePlanner;
    private readonly ILlmAssistant _llm;
    private readonly List<SupportTicket> _tickets = new();
    private readonly Location _defaultOperatorLocation = new("Главный корпус", "101");

    private bool _inputClosed;

    public ConsoleUi()
    {
        _inventory = CreateInventory();
        _routePlanner = new RoutePlanner();
        _llm = new LlmAssistant();
        SeedTickets();
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Интеллектуальная платформа сопровождения ИТ-инфраструктуры");
        Console.WriteLine("Паттерн «Состояние»: жизненный цикл заявки технической поддержки");
        Console.WriteLine();

        while (!_inputClosed)
        {
            Console.Clear();
            PrintHeader("Заявки сотрудников");
            for (int i = 0; i < _tickets.Count; i++)
            {
                Console.WriteLine($"  {i + 1,2}. {_tickets[i].DisplayText}");
            }
            Console.WriteLine();
            Console.WriteLine("  N — новая заявка    I — инвентаризация АРМ    0 — выход");
            Console.Write("Выберите заявку: ");
            string command = Read();
            if (_inputClosed)
            {
                break;
            }

            if (command == "0")
            {
                Console.WriteLine("Выход из программы.");
                break;
            }
            if (command.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                CreateTicket();
                continue;
            }
            if (command.Equals("I", StringComparison.OrdinalIgnoreCase))
            {
                InventoryMenu();
                continue;
            }
            if (int.TryParse(command, out int number) && number >= 1 && number <= _tickets.Count)
            {
                TicketMenu(_tickets[number - 1]);
            }
            else
            {
                Console.WriteLine("Неверный выбор. Нажмите Enter, чтобы продолжить.");
                Read();
            }
        }
    }

    private static InventoryService CreateInventory() => new(new[]
    {
        new Workstation("WS-101", "Acer Veriton M2640", new Location("Главный корпус", "205"), "Иванов И.И."),
        new Workstation("WS-204", "HP ProDesk 400", new Location("Корпус Б", "312"), "Петров П.П."),
        new Workstation("WS-310", "Dell OptiPlex 7010", new Location("Корпус В", "118"), "Сидоров С.С."),
        new Workstation("WS-405", "Lenovo ThinkCentre", new Location("Главный корпус", "101"), "Кузнецова К.К.")
    });

    private void SeedTickets()
    {
        _tickets.Add(new SupportTicket(
            "TCK-1001", _inventory.GetAll()[0], "Иванов И.И.",
            "Не загружается система учёта рабочего времени.", _defaultOperatorLocation));
        _tickets.Add(new SupportTicket(
            "TCK-1002", _inventory.GetAll()[1], "Петров П.П.",
            "Нет доступа к корпоративной сети.", _defaultOperatorLocation));
        _tickets.Add(new SupportTicket(
            "TCK-1003", _inventory.GetAll()[2], "Сидоров С.С.",
            "Самопроизвольно выключается АРМ во время работы.", _defaultOperatorLocation));
    }

    private void TicketMenu(SupportTicket ticket)
    {
        while (!_inputClosed)
        {
            Console.Clear();
            PrintTicket(ticket);
            Console.WriteLine("События:");
            Console.WriteLine("  1 — принять заявку            2 — отказаться                 3 — сообщение");
            Console.WriteLine("  4 — обработать LLM            5 — удалённое подключение      6 — устранено удалённо");
            Console.WriteLine("  7 — не устранено удалённо     8 — построить маршрут          9 — закрыть (выезд)");
            Console.WriteLine("  H — история переходов         C — переписка                  R — ответ LLM и маршрут");
            Console.WriteLine("  O — изменить местоположение оператора      B — назад к списку заявок");
            Console.Write("Команда: ");
            string command = Read().ToUpperInvariant();
            if (_inputClosed)
            {
                return;
            }

            switch (command)
            {
                case "B":
                    return;
                case "1":
                    ticket.Accept();
                    Console.WriteLine("Заявка принята в работу.");
                    break;
                case "2":
                    string reason = Prompt("Причина отказа: ");
                    if (reason.Length > 0)
                    {
                        ticket.Reject(reason);
                    }
                    break;
                case "3":
                    string message = Prompt("Текст сообщения: ");
                    if (message.Length > 0)
                    {
                        ticket.SendMessage("Оператор", message);
                    }
                    break;
                case "4":
                    ticket.ProcessWithLlm(_llm);
                    Console.WriteLine("Черновик ответа сформирован. Просмотр — команда R.");
                    break;
                case "5":
                    ticket.TryRemoteFix();
                    Console.WriteLine("Открыто удалённое подключение к АРМ.");
                    break;
                case "6":
                    ticket.RemoteFixSucceeded(
                        Prompt("Решение (Enter — «Устранено удалённо»): ", "Устранено удалённо"));
                    break;
                case "7":
                    ticket.RemoteFixFailed();
                    Console.WriteLine($"Местоположение АРМ: {ticket.Workstation.Location}");
                    Console.WriteLine($"Местоположение оператора: {ticket.OperatorLocation}");
                    if (ticket.Workstation.Location != ticket.OperatorLocation)
                    {
                        Console.WriteLine("Места не совпадают — предлагается построить маршрут (команда 8).");
                    }
                    break;
                case "8":
                    ticket.BuildRoute(_routePlanner);
                    Console.WriteLine(ticket.RouteInfo);
                    break;
                case "9":
                    ticket.CompleteOnSite(
                        Prompt("Решение (Enter — «Устранено при выезде»): ", "Устранено при выезде"));
                    break;
                case "H":
                    PrintHistory(ticket);
                    break;
                case "C":
                    PrintCorrespondence(ticket);
                    break;
                case "R":
                    PrintResult(ticket);
                    break;
                case "O":
                    ChangeOperatorLocation(ticket);
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine($"Текущее состояние: {ticket.StateName}");
            Console.Write("Enter — продолжить...");
            Read();
        }
    }

    private static void PrintTicket(SupportTicket ticket)
    {
        PrintHeader($"Заявка {ticket.Number} — состояние: {ticket.StateName}");
        Console.WriteLine($"  Сотрудник:       {ticket.Employee}");
        Console.WriteLine($"  АРМ:             {ticket.Workstation.Id} ({ticket.Workstation.Model})");
        Console.WriteLine($"  Местоположение АРМ: {ticket.Workstation.Location}");
        Console.WriteLine($"  Местоположение оператора: {ticket.OperatorLocation}");
        Console.WriteLine($"  Описание:        {ticket.Description}");
        Console.WriteLine($"  Решение:         {ticket.Resolution ?? "не принято"}");
        Console.WriteLine();
    }

    private static void PrintHistory(SupportTicket ticket)
    {
        PrintHeader("История переходов");
        if (ticket.History.Count == 0)
        {
            Console.WriteLine("  История пуста.");
            return;
        }
        for (int i = 0; i < ticket.History.Count; i++)
        {
            Console.WriteLine($"  {i + 1,2}. {ticket.History[i]}");
        }
    }

    private static void PrintCorrespondence(SupportTicket ticket)
    {
        PrintHeader("Переписка с сотрудником");
        Console.WriteLine(ticket.Correspondence.Length == 0
            ? "  Переписка ещё не велась."
            : ticket.Correspondence);
    }

    private static void PrintResult(SupportTicket ticket)
    {
        PrintHeader("Ответ языковой модели и маршрут");
        Console.WriteLine("Ответ LLM:");
        Console.WriteLine(string.IsNullOrEmpty(ticket.LlmDraft)
            ? "  не сформирован"
            : "  " + ticket.LlmDraft);
        Console.WriteLine();
        Console.WriteLine("Маршрут:");
        Console.WriteLine(string.IsNullOrEmpty(ticket.RouteInfo)
            ? "  не построен"
            : "  " + ticket.RouteInfo);
    }

    private void ChangeOperatorLocation(SupportTicket ticket)
    {
        string building = Prompt("Корпус оператора: ");
        string room = Prompt("Комната оператора: ");
        if (building.Length == 0 || room.Length == 0)
        {
            Console.WriteLine("Корпус и комната обязательны.");
            return;
        }

        ticket.OperatorLocation = new Location(building, room);
        ticket.Log($"Местоположение оператора изменено: {ticket.OperatorLocation}");
        Console.WriteLine($"Новое местоположение оператора: {ticket.OperatorLocation}");
    }

    private void CreateTicket()
    {
        Console.Clear();
        PrintHeader("Новая заявка сотрудника");
        var items = _inventory.GetAll();
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"  {i + 1,2}. {items[i]}");
        }
        Console.WriteLine();

        string choice = Prompt("Выберите АРМ: ");
        if (!int.TryParse(choice, out int index) || index < 1 || index > items.Count)
        {
            Console.WriteLine("Неверный номер АРМ.");
            WaitEnter();
            return;
        }

        string employee = Prompt("Сотрудник (Enter — из карточки АРМ): ", items[index - 1].Employee);
        string description = Prompt("Описание проблемы: ");
        if (description.Length == 0)
        {
            Console.WriteLine("Описание обязательно.");
            WaitEnter();
            return;
        }

        string number = $"TCK-{1001 + _tickets.Count}";
        var ticket = new SupportTicket(number, items[index - 1], employee, description, _defaultOperatorLocation);
        _tickets.Add(ticket);
        Console.WriteLine($"Создана заявка {ticket.Number}, состояние: {ticket.StateName}.");
        WaitEnter();
    }

    private void InventoryMenu()
    {
        while (!_inputClosed)
        {
            Console.Clear();
            PrintHeader("Модуль инвентаризации оборудования");
            var items = _inventory.GetAll();
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"  {i + 1,2}. {items[i]}");
            }
            Console.WriteLine();
            Console.WriteLine("  A — добавить   U — изменить   D — удалить   B — назад");
            Console.Write("Команда: ");
            string command = Read().ToUpperInvariant();
            if (_inputClosed)
            {
                return;
            }

            switch (command)
            {
                case "B":
                    return;
                case "A":
                    AddWorkstation();
                    break;
                case "U":
                    UpdateWorkstation();
                    break;
                case "D":
                    DeleteWorkstation();
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }

            WaitEnter();
        }
    }

    private void AddWorkstation()
    {
        string id = Prompt("Инвентарный номер: ");
        if (id.Length == 0)
        {
            Console.WriteLine("Номер обязателен.");
            return;
        }
        if (_inventory.Find(id) is not null)
        {
            Console.WriteLine($"Оборудование {id} уже есть.");
            return;
        }

        string model = Prompt("Модель: ", "Не указано");
        string building = Prompt("Корпус: ", "Не указано");
        string room = Prompt("Комната: ", "—");
        string employee = Prompt("Сотрудник: ", "Не указан");

        _inventory.Add(new Workstation(id, model, new Location(building, room), employee));
        Console.WriteLine($"Оборудование {id} добавлено.");
    }

    private void UpdateWorkstation()
    {
        var item = SelectWorkstation();
        if (item is null)
        {
            return;
        }

        string model = Prompt($"Модель [{item.Model}]: ", item.Model);
        string building = Prompt($"Корпус [{item.Location.Building}]: ", item.Location.Building);
        string room = Prompt($"Комната [{item.Location.Room}]: ", item.Location.Room);
        string employee = Prompt($"Сотрудник [{item.Employee}]: ", item.Employee);

        _inventory.Update(item.Id, model, new Location(building, room), employee);
        Console.WriteLine($"Оборудование {item.Id} изменено.");
    }

    private void DeleteWorkstation()
    {
        var item = SelectWorkstation();
        if (item is null)
        {
            return;
        }

        string answer = Prompt($"Удалить {item.Id}? (Y/N): ");
        if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            _inventory.Delete(item.Id);
            Console.WriteLine($"Оборудование {item.Id} удалено.");
        }
        else
        {
            Console.WriteLine("Удаление отменено.");
        }
    }

    private Workstation? SelectWorkstation()
    {
        string choice = Prompt("Номер строки: ");
        if (!int.TryParse(choice, out int index))
        {
            Console.WriteLine("Неверный ввод.");
            return null;
        }

        var items = _inventory.GetAll();
        if (index < 1 || index > items.Count)
        {
            Console.WriteLine("Строка не найдена.");
            return null;
        }
        return items[index - 1];
    }

    private static void PrintHeader(string title)
    {
        Console.WriteLine(new string('=', 78));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 78));
    }

    private string Prompt(string label, string fallback = "")
    {
        Console.Write(label);
        string value = Read();
        return value.Length == 0 ? fallback : value;
    }

    private void WaitEnter()
    {
        Console.Write("Enter — продолжить...");
        Read();
    }

    private string Read()
    {
        string? line = Console.ReadLine();
        if (line is null)
        {
            _inputClosed = true;
            return string.Empty;
        }
        return line.Trim();
    }
}
