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

# Практическая работа № 6. Паттерн «Фасад»

Библиотека классов и консольный клиент демонстрируют структурный шаблон
**Фасад** в модуле планирования выездов инженеров к неисправным АРМ
интеллектуальной платформы сопровождения ИТ-инфраструктуры.

> По сквозной теме вместо варианта 3 таблицы 7.2 (расчёт стоимости
> туристической путёвки) реализован фасад планирования выездов. Классы
> туристических путёвок из проекта удалены.

Заявка об инциденте содержит номер заявки, идентификатор АРМ, адрес в Москве
и код неисправности. Фасад определяет, можно ли устранить проблему удалённо,
а если нет — строит маршрут, считает стоимость выезда и формирует
уведомление инженеру.

## Роли паттерна

| Роль | Класс | Назначение |
|---|---|---|
| Client | `Program` | обращается только к `EngineerDispatchFacade` |
| Facade | `EngineerDispatchFacade` | координирует планирование выезда |
| Input data | `EngineerTripRequest` | инцидент, АРМ, адрес, код неисправности |
| Subsystem | `DiagnosticsService` | проверка возможности удалённого устранения |
| Subsystem | `RoutePlanner` | построение маршрута до АРМ |
| Subsystem | `TravelCostCalculator` | расчёт стоимости выезда |
| Subsystem | `EngineerNotifier` | уведомление инженера |
| Result | `RoutePlan` | расстояние и время в пути |
| Result | `EngineerTripPlan` | решение и стоимость выезда |

Клиент не знает о классах подсистемы. Он вызывает только
`EngineerDispatchFacade.PlanTrip(request)` и получает `EngineerTripPlan`.

## Правила расчёта

- `DiagnosticsService`: коды `NETWORK` и `SOFTWARE` устраняются удалённо,
  остальные требуют выезда.
- `RoutePlanner`: для известных московских адресов возвращает готовый
  маршрут, для остальных — резервный (12 км / 35 мин).
- `TravelCostCalculator`: учитывает прямые расходы на выезд — бензин
  и расходные материалы. Топливо: 8 л/100 км × 95 руб./л;
  расходные материалы: 1200 руб. за выезд.

## Запуск

```powershell
dotnet run --project .\FacadeReport\src\EngineerDispatch.Client\EngineerDispatch.Client.csproj
```

## Структура

```text
FacadeReport.sln
src/
  EngineerDispatch.Core/
    EngineerTrip.cs                       # заявка, маршрут и план выезда
    EngineerDispatchFacade.cs             # фасад
    Subsystem/
      DiagnosticsService.cs               # удалённая диагностика
      RoutePlanner.cs                     # маршруты по Москве
      TravelCostCalculator.cs             # стоимость выезда
      EngineerNotifier.cs                 # уведомление инженера
  EngineerDispatch.Client/
    Program.cs                            # клиент
diagram/
  facade-class-diagram.drawio
  facade-class-diagram.drawio.svg
```
