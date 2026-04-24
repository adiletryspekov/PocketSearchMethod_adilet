using System;

// Класс-результат работы метода поразрядного поиска
public class PocketSearchResult
{
    // Найденная оптимальная точка x*
    public decimal XOptimal { get; set; }

    // Значение функции в найденной точке f(x*)
    public decimal FxOptimal { get; set; }

    // Конечная погрешность |Hk|
    public decimal FinalInaccuracy { get; set; }

    // Количество выполненных итераций
    public int NumberOfIteration { get; set; }

    // Затраченное время в секундах
    public decimal ElapsedTime { get; set; }

    // Флаг успешного завершения
    public bool Success { get; set; }

    // Сообщение об ошибке (если есть)
    public string ErrorMessage { get; set; }

    // Значение f(x* - tolerance)
    public decimal FxMinusTolerance { get; set; }

    // Значение f(x* + tolerance)
    public decimal FxPlusTolerance { get; set; }

    // Тип найденного экстремума
    public ExtremumType ExtremumType { get; set; }

    // Конструктор по умолчанию
    public PocketSearchResult()
    {
        XOptimal = 0m;
        FxOptimal = 0m;
        FinalInaccuracy = 0m;
        NumberOfIteration = 0;
        ElapsedTime = 0m;
        Success = false;
        ErrorMessage = string.Empty;
        FxMinusTolerance = 0m;
        FxPlusTolerance = 0m;
        ExtremumType = ExtremumType.Minimum;
    }

    // Удобное строковое представление результата
    public override string ToString()
    {
        if (!Success)
        {
            return $"Ошибка: {ErrorMessage}";
        }

        return
            $"Результат поразрядного поиска:" + Environment.NewLine +
            $"Тип экстремума: {ExtremumType}" + Environment.NewLine +
            $"X* = {XOptimal}" + Environment.NewLine +
            $"f(X*) = {FxOptimal}" + Environment.NewLine +
            $"|Hk| = {FinalInaccuracy:E}" + Environment.NewLine +
            $"Итераций: {NumberOfIteration}" + Environment.NewLine +
            $"Время: {ElapsedTime:F4} сек" + Environment.NewLine +
            $"f(x* - Tolerance) = {FxMinusTolerance}" + Environment.NewLine +
            $"f(x* + Tolerance) = {FxPlusTolerance}" + Environment.NewLine +
            $"Статус: Найден";
    }
}
