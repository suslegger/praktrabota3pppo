using System.Text;
using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport;

/// <summary>Консольный клиент: только меню и ввод, решение о событиях принимает состояние.</summary>
public sealed class ConsoleUi
{
    private readonly List<Workstation> _workstations = new();
    private readonly List<SupportTicket> _tickets = new();
    private readonly string _operatorBuilding = "Главный корпус";
    private readonly string _operatorRoom = "101";
    private bool _inputClosed;

    public ConsoleUi()
    {
        Seed();
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        while (!_inputClosed)
        {
            Console.Clear();
            Header("Заявки сотрудников");
            for (int i = 0; i < _tickets.Count; i++)
                Console.WriteLine($"  {i + 1}. {_tickets[i].DisplayText}");
            Console.WriteLine();
            Console.WriteLine("  N — новая заявка    I — инвентаризация    0 — выход");
            string cmd = Read("Выберите заявку: ");
            if (_inputClosed) break;
            if (cmd == "0") { Console.WriteLine("Выход."); break; }
            if (cmd == "N") { CreateTicket(); continue; }
            if (cmd == "I") { InventoryMenu(); continue; }
            if (int.TryParse(cmd, out int n) && n >= 1 && n <= _tickets.Count)
                TicketMenu(_tickets[n - 1]);
            else
                Console.WriteLine("Неверный выбор.");
            Wait();
        }
    }

    private void Seed()
    {
        var ws1 = AddWs("WS-101", "Acer", "Главный корпус", "205", "Иванов И.И.");
        var ws2 = AddWs("WS-204", "HP", "Корпус Б", "312", "Петров П.П.");
        var ws3 = AddWs("WS-310", "Dell", "Корпус В", "118", "Сидоров С.С.");
        _tickets.Add(new SupportTicket("TCK-1001", ws1, ws1.Employee, "Не загружается учётная система", _operatorBuilding, _operatorRoom));
        _tickets.Add(new SupportTicket("TCK-1002", ws2, ws2.Employee, "Нет доступа к сети", _operatorBuilding, _operatorRoom));
        _tickets.Add(new SupportTicket("TCK-1003", ws3, ws3.Employee, "Перегрев процессора", _operatorBuilding, _operatorRoom));
    }

    private Workstation AddWs(string id, string model, string building, string room, string employee)
    {
        var ws = new Workstation(id, model, building, room, employee);
        _workstations.Add(ws);
        return ws;
    }

    private void TicketMenu(SupportTicket ticket)
    {
        while (!_inputClosed)
        {
            Console.Clear();
            Header($"Заявка {ticket.Number} — {ticket.StateName}");
            Console.WriteLine($"  Сотрудник: {ticket.Employee}    АРМ: {ticket.Workstation}");
            Console.WriteLine($"  Описание: {ticket.Description}");
            Console.WriteLine($"  Оператор: {_operatorBuilding}, комн. {_operatorRoom}");
            Console.WriteLine($"  Решение: {ticket.Resolution ?? "не принято"}");
            Console.WriteLine();
            Console.WriteLine("  1 — принять   2 — отказать   3 — сообщение   4 — LLM");
            Console.WriteLine("  5 — устранено удалённо   6 — не устранено   7 — закрыть выезд");
            Console.WriteLine("  H — история/ответ/маршрут   B — назад");
            string cmd = Read("Команда: ").ToUpperInvariant();
            if (_inputClosed) return;
            if (cmd == "B") return;
            switch (cmd)
            {
                case "1": ticket.Accept(); break;
                case "2":
                    string reason = Read("Причина отказа: ");
                    if (reason.Length > 0) ticket.Reject(reason);
                    break;
                case "3":
                    string text = Read("Сообщение: ");
                    if (text.Length > 0) ticket.Message("Оператор", text);
                    break;
                case "4": ticket.ProcessWithLlm(); break;
                case "5": ticket.RemoteFixed(Read("Решение: ", "Устранено удалённо")); break;
                case "6": ticket.RemoteFailed(); break;
                case "7": ticket.Close(Read("Решение: ", "Устранено при выезде")); break;
                case "H":
                    Console.WriteLine();
                    Header("История");
                    foreach (var line in ticket.History) Console.WriteLine("  " + line);
                    Header("Переписка");
                    Console.WriteLine(ticket.Correspondence.Length == 0 ? "  —" : ticket.Correspondence);
                    Header("Ответ LLM и маршрут");
                    Console.WriteLine("  LLM: " + (ticket.LlmReply.Length == 0 ? "—" : ticket.LlmReply));
                    Console.WriteLine("  " + (ticket.RouteInfo.Length == 0 ? "Маршрут не построен" : ticket.RouteInfo));
                    break;
                default: Console.WriteLine("Неизвестная команда."); break;
            }
            Wait();
        }
    }

    private void CreateTicket()
    {
        Console.Clear();
        Header("Новая заявка");
        for (int i = 0; i < _workstations.Count; i++)
            Console.WriteLine($"  {i + 1}. {_workstations[i]}");
        string choice = Read("АРМ: ");
        if (!int.TryParse(choice, out int n) || n < 1 || n > _workstations.Count)
        {
            Console.WriteLine("Неверный номер АРМ.");
            Wait();
            return;
        }
        string description = Read("Описание проблемы: ");
        if (description.Length == 0) { Console.WriteLine("Описание обязательно."); Wait(); return; }
        var ws = _workstations[n - 1];
        var ticket = new SupportTicket($"TCK-{1001 + _tickets.Count}", ws, ws.Employee,
            description, _operatorBuilding, _operatorRoom);
        _tickets.Add(ticket);
        Console.WriteLine($"Создана {ticket.Number}.");
        Wait();
    }

    private void InventoryMenu()
    {
        while (!_inputClosed)
        {
            Console.Clear();
            Header("Инвентаризация АРМ");
            for (int i = 0; i < _workstations.Count; i++)
                Console.WriteLine($"  {i + 1}. {_workstations[i]}");
            Console.WriteLine("  A — добавить   U — изменить   D — удалить   B — назад");
            string cmd = Read("Команда: ").ToUpperInvariant();
            if (_inputClosed) return;
            if (cmd == "B") return;
            if (cmd == "A")
            {
                string id = Read("Номер: ");
                if (id.Length == 0 || _workstations.Any(w => w.Id == id)) { Console.WriteLine("Неверный номер."); Wait(); continue; }
                AddWs(id, Read("Модель: ", "Не указана"), Read("Корпус: ", "Не указан"),
                    Read("Комната: ", "—"), Read("Сотрудник: ", "Не указан"));
            }
            else if (cmd == "U" || cmd == "D")
            {
                string pick = Read("Номер строки: ");
                if (!int.TryParse(pick, out int n) || n < 1 || n > _workstations.Count)
                {
                    Console.WriteLine("Строка не найдена."); Wait(); continue;
                }
                var ws = _workstations[n - 1];
                if (cmd == "U")
                {
                    ws.Model = Read("Модель: ", ws.Model);
                    ws.Building = Read("Корпус: ", ws.Building);
                    ws.Room = Read("Комната: ", ws.Room);
                    ws.Employee = Read("Сотрудник: ", ws.Employee);
                }
                else
                {
                    _workstations.Remove(ws);
                    Console.WriteLine($"{ws.Id} удалён.");
                }
            }
            else Console.WriteLine("Неизвестная команда.");
            Wait();
        }
    }

    private static void Header(string text)
    {
        Console.WriteLine(new string('=', 70));
        Console.WriteLine(text);
        Console.WriteLine(new string('=', 70));
    }

    private string Read(string prompt, string fallback = "")
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (line is null) { _inputClosed = true; return fallback; }
        string value = line.Trim();
        return value.Length == 0 ? fallback : value;
    }

    private void Wait() { Console.Write("Enter — продолжить..."); Read(""); }
}
