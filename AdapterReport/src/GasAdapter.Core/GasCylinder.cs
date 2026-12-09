namespace ItSupport.GasAdapter.Core;

/// <summary>
/// Адаптируемый класс: баллон с газом системы пожаротушения серверной.
/// Атрибуты реализованы как автоматические свойства (вариант 1 — адаптер объектов).
/// </summary>
public sealed class GasCylinder
{
    private const double R = 8.314462618;

    public GasCylinder(double volume, double mass, double molar)
    {
        if (volume <= 0)
            throw new ArgumentOutOfRangeException(nameof(volume), "Объём должен быть положительным.");
        if (mass <= 0)
            throw new ArgumentOutOfRangeException(nameof(mass), "Масса должна быть положительной.");
        if (molar <= 0)
            throw new ArgumentOutOfRangeException(nameof(molar), "Молярная масса должна быть положительной.");

        Volume = volume;
        Mass = mass;
        Molar = molar;
    }

    /// <summary>Объём баллона, м³.</summary>
    public double Volume { get; set; }

    /// <summary>Масса газа, кг.</summary>
    public double Mass { get; set; }

    /// <summary>Молярная масса газа, кг/моль.</summary>
    public double Molar { get; set; }

    /// <summary>Количество вещества, моль.</summary>
    public double AmountOfMatter() => Mass / Molar;

    /// <summary>
    /// Давление в баллоне при заданной температуре газа, МПа.
    /// Используется уравнение состояния идеального газа: P = (m / M) * R * T / V.
    /// </summary>
    public double GetPressure(int temperatureCelsius)
    {
        double temperatureKelvin = temperatureCelsius + 273.15;
        double pressurePascal = AmountOfMatter() * R * temperatureKelvin / Volume;
        return pressurePascal / 1_000_000.0;
    }

    /// <summary>Строка с данными об объекте.</summary>
    public override string ToString() =>
        $"Баллон: V = {Volume:F3} м3, m = {Mass:F2} кг, M = {Molar:F3} кг/моль; " +
        $"n = {AmountOfMatter():F1} моль, P(20 °C) = {GetPressure(20):F2} МПа";
}
