namespace ItSupport.GasAdapter.Core;

/// <summary>
/// Целевой интерфейс, который ожидает клиент платформы сопровождения.
/// </summary>
public interface IPressureControl
{
    /// <summary>
    /// Определить изменение давления при изменении температуры
    /// с начальной температуры <paramref name="t0"/> на <paramref name="dT"/> градусов.
    /// Результат — в мегапаскалях.
    /// </summary>
    double CalculateDp(int t0, int dT);

    /// <summary>Изменить массу газа в баллоне на величину <paramref name="dm"/> кг.</summary>
    void ModifMass(double dm);

    /// <summary>Возвращает строку с данными об объекте.</summary>
    string GetData();
}
