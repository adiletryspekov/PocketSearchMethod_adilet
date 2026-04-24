using org.mariuszgromada.math.mxparser;
using System;
using System.Globalization;
using System.Linq.Expressions;
using mxp = org.mariuszgromada.math.mxparser;

public static class Validator
{
    // ==========================================================
    // КОНСТАНТЫ
    // ==========================================================

    private const decimal MIN_TOLERANCE = 1e-29m;
    private const decimal MAX_TOLERANCE = 1m;

    private const decimal MIN_STEP = 1e-12m;
    private const decimal MAX_STEP = 1e+6m;

    private const decimal MIN_R = 1m;

    // ==========================================================
    // ВАЛИДАЦИЯ ФУНКЦИИ
    // ==========================================================

    public static bool ValidateFunction(string expression, out string errorMsg)
    {
        errorMsg = "";

        if (string.IsNullOrWhiteSpace(expression))
        {
            errorMsg = "Ошибка функции: функция не может быть пустой";
            return false;
        }

        try
        {
            var arg = new mxp.Argument("x=1");
            var expr = new mxp.Expression(expression, arg);

            if (!expr.checkSyntax())
            {
                errorMsg = "Ошибка функции: некорректное математическое выражение";
                return false;
            }

            double result = expr.calculate();

            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                errorMsg = "Ошибка функции: функция возвращает NaN или Infinity";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            errorMsg = $"Ошибка функции: {ex.Message}";
            return false;
        }
    }

    // ==========================================================
    // ВАЛИДАЦИЯ ЧИСЛОВЫХ ПАРАМЕТРОВ
    // ==========================================================

    public static bool ValidateTolerance(decimal tolerance, out string errorMsg)
    {
        errorMsg = "";

        if (tolerance <= 0)
        {
            errorMsg = "Ошибка Tolerance: значение должно быть положительным";
            return false;
        }

        if (tolerance < MIN_TOLERANCE)
        {
            errorMsg = $"Ошибка Tolerance: Tolerance ≥ {MIN_TOLERANCE}";
            return false;
        }

        if (tolerance > MAX_TOLERANCE)
        {
            errorMsg = $"Ошибка Tolerance: Tolerance ≤ {MAX_TOLERANCE}";
            return false;
        }

        return true;
    }

    public static bool ValidateStep(decimal stepSize, out string errorMsg)
    {
        errorMsg = "";

        if (stepSize <= 0)
        {
            errorMsg = "Ошибка шага: H0 должен быть > 0";
            return false;
        }

        if (stepSize < MIN_STEP || stepSize > MAX_STEP)
        {
            errorMsg = $"Ошибка шага: {MIN_STEP} ≤ H0 ≤ {MAX_STEP}";
            return false;
        }

        return true;
    }

    public static bool ValidateR(decimal r, out string errorMsg)
    {
        errorMsg = "";

        if (r <= MIN_R)
        {
            errorMsg = "Ошибка параметра R: R должен быть > 1";
            return false;
        }

        return true;
    }

    public static bool ValidateIterations(int maxIterations, out string errorMsg)
    {
        errorMsg = "";

        if (maxIterations <= 0)
        {
            errorMsg = "Ошибка итераций: количество итераций должно быть > 0";
            return false;
        }

        return true;
    }

    public static bool ValidateTime(decimal maxTime, out string errorMsg)
    {
        errorMsg = "";

        if (maxTime <= 0)
        {
            errorMsg = "Ошибка времени: максимальное время должно быть > 0";
            return false;
        }

        return true;
    }

    // ==========================================================
    // УНИВЕРСАЛЬНЫЙ ПАРСЕР DECIMAL (С НАУЧНОЙ НОТАЦИЕЙ)
    // ==========================================================

    public static decimal ParseDecimal(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException("Пустое значение");

        text = text.Trim().ToLowerInvariant();

        if (!text.Contains("e"))
            return decimal.Parse(text, CultureInfo.InvariantCulture);

        var parts = text.Split('e');
        if (parts.Length != 2)
            throw new FormatException("Некорректный формат научной нотации");

        decimal baseValue = decimal.Parse(parts[0], CultureInfo.InvariantCulture);
        int exponent = int.Parse(parts[1], CultureInfo.InvariantCulture);

        decimal power = (decimal)Math.Pow(10, Math.Abs(exponent));

        return exponent >= 0
            ? baseValue * power
            : baseValue / power;
    }
}
