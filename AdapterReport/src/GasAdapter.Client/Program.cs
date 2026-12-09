using System.Globalization;
using System.Text;
using ItSupport.GasAdapter.Core;

namespace ItSupport.GasAdapter.Client;

/// <summary>
/// Клиент платформы. Работает с баллоном только через целевой интерфейс
/// <see cref="IPressureControl"/> и не зависит от класса <see cref="GasCylinder"/>.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        var cylinder = new GasCylinder(volume: 0.04, mass: 5.0, molar: 0.028);
        IPressureControl control = new GasCylinderAdapter(cylinder);

        Console.WriteLine("=== Модуль контроля газового пожаротушения серверной ===");
        Console.WriteLine();
        Console.WriteLine("Данные баллона через IPressureControl.GetData():");
        Console.WriteLine("  " + control.GetData());
        Console.WriteLine();

        Console.WriteLine("Изменение давления при нагреве:");
        Console.WriteLine($"  CalculateDp(20, 10) = {control.CalculateDp(20, 10):F4} МПа");
        Console.WriteLine($"  CalculateDp(20, 20) = {control.CalculateDp(20, 20):F4} МПа");
        Console.WriteLine();

        const double dm = -0.5;
        control.ModifMass(dm);
        Console.WriteLine($"После ModifMass({dm:+0.0;-0.0}) масса уменьшилась на 0,5 кг:");
        Console.WriteLine("  " + control.GetData());
        Console.WriteLine();

        Console.WriteLine("Состояние после обслуживания:");
        Console.WriteLine($"  CalculateDp(20, 10) = {control.CalculateDp(20, 10):F4} МПа");
    }
}
