using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using aziretParser;
using PocketSearchMethod_adilet;

public static class PocketSearchSolver
{
    public static PocketSearchResult Solve(PocketSearchInput input)
    {
        var result = new PocketSearchResult
        {
            ExtremumType = input.ExtremumType,
            Success = false
        };

        try
        {
            // Исходная функция
            string func = input.Function;

            // Функция для вычислений
            Func<decimal, decimal> evaluateFunction = x =>
            {
                try
                {
                    return ParserDecimal.Compute(func, x);
                }
                catch (Exception ex)
                {
                    throw new ArithmeticException($"Ошибка при вычислении функции: {ex.Message}");
                }
            };
            
            // Таймер
            var stopwatch = Stopwatch.StartNew();

            // Начальные условия
            decimal xCurrent = input.X0;
            decimal H0 = input.StepSize;
            decimal Hk = H0;
            int iteration = 0;
            decimal xOptimal = xCurrent;

            // Вычисляем начальное значение функции
            decimal fxCurrent = evaluateFunction(xCurrent);

            if (input.ExtremumType == ExtremumType.Minimum)
            {
                // Цикл для нахождения минимума
                while (iteration < input.MaxIterations &&
                       stopwatch.Elapsed.TotalSeconds < (double)input.MaxTime)
                {
                    iteration++;

                    decimal xTrial = xCurrent + Hk;
                    decimal fxTrial = evaluateFunction(xTrial);

                    if (fxTrial >= fxCurrent) // Функция не улучшилась
                    {
                        // Критерий останова
                        if (Math.Abs(H0) < input.Tolerance /*/ input.ParametrR*/)
                        {
                            xTrial = xCurrent;
                            fxTrial = fxCurrent;
                            Hk = H0;
                            break;
                        }

                        // Смена направления и уменьшение шага
                        Hk = -H0 / input.ParametrR;
                        H0 = Hk;

                        // Остаёмся в текущей точке
                        xTrial = xCurrent;
                        fxTrial = fxCurrent;
                    }
                    else // Функция улучшилась
                    {
                        xCurrent = xTrial;
                        fxCurrent = fxTrial;
                        H0 = Hk;
                    }

                    xCurrent = xTrial;
                    fxCurrent = fxTrial;
                    xOptimal = xCurrent;

                    if ((Math.Abs(H0) > input.Tolerance /*/ input.ParametrR*/) && (iteration == input.MaxIterations))
                    {
                        if (Math.Abs(H0) < input.StepSize)
                        {
                            var response = MessageBox.Show(
                                $"Достигнуто максимальное количество итераций ({iteration}), " +
                                $"но требуемая точность ({input.Tolerance}) не достигнута. " +
                                $"Текущая точность: {Math.Abs(Hk)}" + Environment.NewLine + Environment.NewLine +
                                "Увеличить количество итераций в 2 раза?",
                                "Итерации исчерпаны",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (response == DialogResult.Yes)
                            {
                                input.MaxIterations *= 2;
                                stopwatch.Restart();
                            }
                        }
                    }
                }
            }
            else if (input.ExtremumType == ExtremumType.Maximum)
            {
                // Цикл для нахождения максимума
                while (iteration < input.MaxIterations &&
                       stopwatch.Elapsed.TotalSeconds < (double)input.MaxTime)
                {
                    iteration++;

                    decimal xTrial = xCurrent + Hk;
                    decimal fxTrial = evaluateFunction(xTrial);

                    if (fxTrial <= fxCurrent) // Функция не улучшилась
                    {
                        // Критерий останова
                        if (Math.Abs(H0) < input.Tolerance /*/ input.ParametrR*/)
                        {
                            xTrial = xCurrent;
                            fxTrial = fxCurrent;
                            Hk = H0;
                            break;
                        }

                        // Смена направления и уменьшение шага
                        Hk = -H0 / input.ParametrR;
                        H0 = Hk;

                        // Остаёмся в текущей точке
                        xTrial = xCurrent;
                        fxTrial = fxCurrent;
                    }
                    else // Функция улучшилась
                    {
                        xCurrent = xTrial;
                        fxCurrent = fxTrial;
                        H0 = Hk;
                    }

                    xCurrent = xTrial;
                    fxCurrent = fxTrial;
                    xOptimal = xCurrent;

                    if ((Math.Abs(H0) > input.Tolerance /*/ input.ParametrR*/) && (iteration == input.MaxIterations))
                    {
                        if (Math.Abs(H0) < input.StepSize)
                        {
                            var response = MessageBox.Show(
                                $"Достигнуто максимальное количество итераций ({iteration}), " +
                                $"но требуемая точность ({input.Tolerance}) не достигнута. " +
                                $"Текущая точность: {Math.Abs(Hk)}" + Environment.NewLine + Environment.NewLine +
                                "Увеличить количество итераций в 2 раза?",
                                "Итерации исчерпаны",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (response == DialogResult.Yes)
                            {
                                input.MaxIterations *= 2;
                                stopwatch.Restart();
                            }
                        }
                    }

                }
            }

            stopwatch.Stop();
            // Реальные значения функции
            decimal fxOptimal = evaluateFunction(xOptimal);
            decimal fxMinus = evaluateFunction(xOptimal - input.Tolerance);
            decimal fxPlus = evaluateFunction(xOptimal + input.Tolerance);

            // Заполняем результат
            result.XOptimal = xOptimal;
            result.FxOptimal = fxOptimal;
            result.FinalInaccuracy = Math.Abs(Hk);
            result.NumberOfIteration = iteration;
            result.ElapsedTime = (decimal)stopwatch.Elapsed.TotalSeconds;
            result.FxMinusTolerance = fxMinus;
            result.FxPlusTolerance = fxPlus;
            result.Success = true;
        }
        catch (Exception ex)
        {
            result.ErrorMessage = ex.Message;
            result.Success = false;
        }

        return result;
    }
}
