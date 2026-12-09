# Практическая работа № 6. Паттерн «Адаптер» (объектный)

Библиотека классов и консольный клиент демонстрируют структурный шаблон
**Адаптер объекта** (вариант 1). Модуль подключает баллон с газом системы
пожаротушения серверной к платформе сопровождения ИТ-инфраструктуры:
платформа умеет работать только с интерфейсом `IPressureControl`,
а реальный баллон имеет другой набор операций.

## Роли паттерна

| Роль | Класс | Назначение |
|---|---|---|
| Client | `Program` | работает с баллоном только через `IPressureControl` |
| Target | `IPressureControl` | `CalculateDp`, `ModifMass`, `GetData` |
| Adapter | `GasCylinderAdapter` | реализует `IPressureControl` через ссылку на объект и делегирование |
| Adaptee | `GasCylinder` | `Volume`, `Mass`, `Molar`, `GetPressure`, `AmountOfMatter`, `ToString` |

Атрибуты `GasCylinder` реализованы как автоматические свойства — это
требование варианта 1 (адаптер объектов).

## Расчёт

Давление считается по уравнению состояния идеального газа:

```text
P = (m / M) * R * T / V
```

- `m` — масса газа, кг;
- `M` — молярная масса, кг/моль;
- `R = 8.314462618` Дж/(моль·К);
- `T` — абсолютная температура, К;
- `V` — объём баллона, м³.

`CalculateDp(T0, dT)` возвращает разность давлений при `T0 + dT` и `T0`
в мегапаскалях, `ModifMass(dm)` изменяет массу газа, `GetData()` делегирует
вывод адаптируемому классу.

## Запуск

```powershell
dotnet run --project .\AdapterReport\src\GasAdapter.Client\GasAdapter.Client.csproj
```

## Структура

```text
AdapterReport.sln
src/
  GasAdapter.Core/
    IPressureControl.cs       # целевой интерфейс
    GasCylinder.cs            # адаптируемый класс
    GasCylinderAdapter.cs     # адаптер объекта
  GasAdapter.Client/
    Program.cs                # клиент
diagram/
  adapter-class-diagram.drawio
  adapter-class-diagram.drawio.svg
```
