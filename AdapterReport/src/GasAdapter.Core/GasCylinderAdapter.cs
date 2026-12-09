namespace ItSupport.GasAdapter.Core;

/// <summary>
/// Адаптер объекта: реализует целевой интерфейс через композицию с <see cref="GasCylinder"/>.
/// Клиент работает с <see cref="IPressureControl"/> и не знает о внутреннем устройстве баллона.
/// </summary>
public sealed class GasCylinderAdapter : IPressureControl
{
    private readonly GasCylinder _cylinder;

    public GasCylinderAdapter(GasCylinder cylinder)
        => _cylinder = cylinder ?? throw new ArgumentNullException(nameof(cylinder));

    public double CalculateDp(int t0, int dT)
        => _cylinder.GetPressure(t0 + dT) - _cylinder.GetPressure(t0);

    public void ModifMass(double dm)
    {
        double newMass = _cylinder.Mass + dm;

        if (newMass <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(dm), "Масса газа должна оставаться положительной.");

        _cylinder.Mass = newMass;
    }

    public string GetData() => _cylinder.ToString();
}
