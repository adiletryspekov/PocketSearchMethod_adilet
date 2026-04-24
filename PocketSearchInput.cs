using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PocketSearchMethod_adilet
{
    // Класс-инициализатор для входных данных
    // метода поразрядного поиска экстремума
    public class PocketSearchInput
    {
        // Целевая функция в виде строки
        public string Function { get; set; }

        // Начальная точка
        public decimal X0 { get; set; }

        // Допустимая погрешность (критерий остановки)
        public decimal Tolerance { get; set; }

        // Начальный шаг поиска H0
        public decimal StepSize { get; set; }

        // Параметр R (коэффициент уменьшения шага)
        public decimal ParametrR { get; set; }

        // Максимальное количество итераций
        public int MaxIterations { get; set; }

        // Максимальное время выполнения (сек)
        public decimal MaxTime { get; set; }

        // Тип экстремума (минимум / максимум)
        public ExtremumType ExtremumType { get; set; }

        // Конструктор с параметрами
        public PocketSearchInput(
            string function,
            decimal x0,
            decimal tolerance,
            decimal stepSize,
            decimal parametrR,
            int maxIterations,
            decimal maxTime,
            ExtremumType extremumType)
        {
            Function = function;
            X0 = x0;
            Tolerance = tolerance;
            StepSize = stepSize;
            ParametrR = parametrR;
            MaxIterations = maxIterations;
            MaxTime = maxTime;
            ExtremumType = extremumType;
        }

        // Конструктор по умолчанию
        public PocketSearchInput()
        {
            Function = string.Empty;
            X0 = 0m;
            Tolerance = 1e-20m;
            StepSize = 0.1m;
            ParametrR = 2m;
            MaxIterations = 500;
            MaxTime = 60m;
            ExtremumType = ExtremumType.Minimum;
        }
    }

}

// Тип искомого экстремума
public enum ExtremumType
{
    Minimum,
    Maximum
}
