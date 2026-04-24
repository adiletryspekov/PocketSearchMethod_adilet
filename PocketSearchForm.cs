using System;
using System.Drawing;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Runtime.InteropServices;

namespace PocketSearchMethod_adilet
{
    public partial class PocketSearchForm : Form
    {
        private Excel.Application _excelApp;
        private Excel.Workbook _workbook;
        private Excel.Worksheet _worksheet;

        public PocketSearchForm()
        {
            InitializeComponent();
        }

        // ==========================================================
        // КНОПКА ЗАПУСКА ПОИСКА ЭКСТРЕМУМА
        // ==========================================================
        private void buttonRunPocket_Click(object sender, EventArgs e)
        {
            buttonClearOutputs_Click(sender, e);

            try
            {
                if (!ValidateInput(out PocketSearchInput input))
                    return;

                PocketSearchResult result = PocketSearchSolver.Solve(input);

                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage,
                        "Ошибка выполнения",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                ShowResult(result, input);
                textBoxMaxIterations.Text = input.MaxIterations.ToString();
                /*ValidateExtremum(result, input);*/

                if (!ValidateExtremum(result, input))
                {
                    MessageBox.Show("Внимание: экстремум не прошёл валидацию!",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Экстремум успешно найден!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Неожиданная ошибка:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================================
        // ВАЛИДАЦИЯ ВХОДНЫХ ДАННЫХ
        // ==========================================================
        private bool ValidateInput(out PocketSearchInput input)
        {
            input = null;
            try
            {
                string error;

                string function = comboBoxFunction.Text.Trim();
                if (!Validator.ValidateFunction(function, out error))
                {
                    ShowError(error);
                    return false;
                }

                if (!TryParseDecimal(textBoxStartX, "x0", out decimal x0)) return false;
                if (!TryParseDecimal(textBoxTolerance, "Tolerance", out decimal tolerance)) return false;
                if (!Validator.ValidateTolerance(tolerance, out error)) { ShowError(error); return false; }
                if (!TryParseDecimal(textBoxStepSize, "StepSize", out decimal stepSize)) return false;
                if (!TryParseDecimal(textBoxR, "R", out decimal r)) return false;
                if (!int.TryParse(textBoxMaxIterations.Text, out int maxIterations) || !Validator.ValidateIterations(maxIterations, out error)) { ShowError(error); return false; }
                if (!TryParseDecimal(textBoxMaxTime, "MaxTime", out decimal maxTime)) return false;
                if (!Validator.ValidateTime(maxTime, out error)) { ShowError(error); return false; }

                // ===========================
                // Проверка выбранного RadioButton
                // ===========================
                ExtremumType extrType;
                if (radioButtonMin.Checked)
                {
                    extrType = ExtremumType.Minimum;
                }
                else if (radioButtonMax.Checked)
                {
                    extrType = ExtremumType.Maximum;
                }
                else
                {
                    ShowError("Необходимо выбрать тип экстремума: Минимум или Максимум.");
                    return false;
                }

                function = function.Replace('.', ',');
                input = new PocketSearchInput
                {
                    Function = function,
                    X0 = x0,
                    Tolerance = tolerance,
                    StepSize = stepSize,
                    ParametrR = r,
                    MaxIterations = maxIterations,
                    MaxTime = maxTime,
                    ExtremumType = extrType
                };

                return true;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка валидации:\n" + ex.Message);
                return false;
            }
        }

        // ==========================================================
        // ВЫВОД РЕЗУЛЬТАТОВ
        // ==========================================================
        private void ShowResult(PocketSearchResult result, PocketSearchInput input)
        {
            textBoxOptimalX.Text = result.XOptimal.ToString();
            textBoxFx.Text = result.FxOptimal.ToString();
            textBoxFInaccuracy.Text = result.FinalInaccuracy.ToString();
            textBoxNumberOfIteration.Text = result.NumberOfIteration.ToString();
            textBoxElapsedTime.Text = result.ElapsedTime.ToString("F4");

            textBoxFxMinusTolerance.Text = result.FxMinusTolerance.ToString();
            textBoxFxPlusTolerance.Text = result.FxPlusTolerance.ToString();
        }

        // ==========================================================
        // ВАЛИДАЦИЯ ЭКСТРЕМУМА
        // ==========================================================
        private bool ValidateExtremum(PocketSearchResult result, PocketSearchInput input)
        {
            decimal validMinus = result.FxOptimal - result.FxMinusTolerance;
            decimal validPlus = result.FxOptimal - result.FxPlusTolerance;

            textBoxFxMinusFxMinusTolerance.Text = validMinus.ToString();
            textBoxFxMinusFxPlusTolerance.Text = validPlus.ToString();


            string message;

            if ((validMinus <= 0 && validPlus <= 0) && input.ExtremumType == ExtremumType.Minimum && result.FinalInaccuracy <= input.Tolerance)
            {
                // Локальный минимум
                message = "✓ Валидация пройдена: найден локальный минимум." + Environment.NewLine + 
                    "X* = " + result.XOptimal + " является решением функции, так как знак:" + Environment.NewLine + 
                    "[f(X*) - f(X* - Tolerance)] = " + Math.Sign(validMinus) + Environment.NewLine +
                    "[f(X*) - f(X* + Tolerance)] = " + Math.Sign(validPlus) + Environment.NewLine + 
                    "Результат x* " + result.XOptimal.ToString() + " был найден с ошибкой Abs(Hk) = " + result.FinalInaccuracy.ToString("E") 
                    + ", что <= чем Погрешность (Tolerance) = " + /*input.Tolerance.ToString("E") +*/ textBoxTolerance.Text;

                textBoxValidation.BackColor = Color.LightGreen;
                textBoxValidation.Text = message;
                return true;
            }
            else if ((validMinus >= 0 && validPlus >= 0) && (input.ExtremumType == ExtremumType.Maximum) && (result.FinalInaccuracy <= input.Tolerance))
            {
                // Локальный максимум
                message = "✓ Валидация пройдена: найден локальный максимум." + Environment.NewLine +
                    "X* = " + result.XOptimal + " является решением функции, так как знак:" + Environment.NewLine +
                    "[f(X*) - f(X* - Tolerance)] = " + Math.Sign(validMinus) + Environment.NewLine +
                    "[f(X*) - f(X* + Tolerance)] = " + Math.Sign(validPlus) + Environment.NewLine +
                    "Результат x* " + result.XOptimal.ToString() + " был найден с ошибкой Abs(Hk) = " + result.FinalInaccuracy.ToString("E")
                    + ", что <= чем Погрешность (Tolerance) = " + /*input.Tolerance.ToString("E")*/textBoxTolerance.Text;

                textBoxValidation.BackColor = Color.LightGreen;
                textBoxValidation.Text = message;
                return true;
            }
            else
            {
                // Экстремум не подтверждён
                message =
                    "⚠ Валидация не пройдена: экстремум не подтверждён." + Environment.NewLine +
                    "Значения функции в окрестности точки X* изменяются неоднозначно:" + Environment.NewLine +
                    "[f(X*) − f(X* − h)] и [f(X*) − f(X* + h)] имеют разные знаки или Abs(Hk) = " + result.FinalInaccuracy + " > " + input.Tolerance + Environment.NewLine +
                    "Это означает, что точка X* = " + result.XOptimal +
                    " не является ни локальным минимумом, ни локальным максимумом " +
                    "при выбранной погрешности Tolerance = " + /*input.Tolerance.ToString("E")*/  textBoxTolerance.Text + 
                    ".";

                textBoxValidation.BackColor = Color.LightYellow;
                textBoxValidation.Text = message;
                return false;
            }
        }

        // ==========================================================
        // ОЧИСТКА ПОЛЕЙ
        // ==========================================================
        private void buttonClearOutputs_Click(object sender, EventArgs e)
        {
            textBoxOptimalX.Clear();
            textBoxFx.Clear();
            textBoxFInaccuracy.Clear();
            textBoxNumberOfIteration.Clear();
            textBoxElapsedTime.Clear();
            textBoxFxMinusTolerance.Clear();
            textBoxFxPlusTolerance.Clear();
            textBoxFxMinusFxMinusTolerance.Clear();
            textBoxFxMinusFxPlusTolerance.Clear();
            textBoxValidation.Clear();
            textBoxValidation.BackColor = SystemColors.Window;
        }

        // ==========================================================
        // ИНСТРУКЦИЯ
        // ==========================================================
        private void buttonTutorial_Click(object sender, EventArgs e)
        {
            string tutorial =
                "ИНСТРУКЦИЯ ПО РАБОТЕ С ПРОГРАММОЙ\n" +
                "Метод поразрядного поиска для экстремумов функции\n\n" +
                "ВСЕ НЕЦЕЛЫЕ ЗНАЧЕНИЯ ВВОДИТЕ ЧЕРЕЗ ТОЧКУ!!!" +
                "1. Целевая функция f(x)\n" +
                "2. Начальная точка x0\n" +
                "3. Tolerance — критерий остановки\n" +
                "4. Шаг поиска (H0)\n" +
                "5. Параметр R — коэффициент уменьшения шага\n" +
                "6. MaxIterations — максимальное количество итераций\n" +
                "7. MaxTime — максимальное время выполнения (сек)\n\n" +
                "РЕЗУЛЬТАТЫ:\nX* — найденная точка экстремума\nf(X*) — значение функции в точке X*";
            MessageBox.Show(tutorial, "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==========================================================
        // ПОСТРОЕНИЕ ГРАФИКА
        // ==========================================================
        private void buttonDrawGraph_Click(object sender, EventArgs e)
        {
            try
            {
                if (!InitExcel())
                    return;

                string function = comboBoxFunction.Text.Trim();
                if (!Validator.ValidateFunction(function, out string error))
                {
                    ShowError(error);
                    return;
                }

                if (!TryParseDecimal(textBoxStartX, "x0", out decimal x0))
                    return;

                decimal left = x0;
                decimal right = x0 + 3m;

                _worksheet.Cells[2, 1] = "f(x)=" + function;
                _worksheet.Cells[4, 9] = left;
                _worksheet.Cells[4, 10] = right;

                string excelFormula = function.Replace("x", "D4").ToUpper();
                _worksheet.Range["E4:E10003"].Formula = "=" + excelFormula;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка построения графика:\n" + ex.Message);
            }
        }

        // ==========================================================
        // УСТАНОВКА X0 ИЗ EXCEL
        // ==========================================================
        private void buttonSetPoints_Click(object sender, EventArgs e)
        {
            try
            {
                if (!InitExcel()) return;
                object val = _worksheet.Cells[4, 9].Value;
                if (val != null)
                {
                    textBoxStartX.Text = val.ToString();
                    MessageBox.Show("Начальная точка установлена из графика!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при установке x0:\n" + ex.Message);
            }
        }

        // ==========================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ==========================================================
        private bool TryParseDecimal(TextBox box, string name, out decimal value)
        {
            try
            {
                value = Validator.ParseDecimal(box.Text);
                return true;
            }
            catch
            {
                ShowError($"Ошибка формата {name}");
                value = 0;
                return false;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool InitExcel()
        {
            try
            {
                // Проверка: Excel был создан, но пользователь его закрыл
                if (_excelApp != null)
                {
                    try
                    {
                        // Пробуем обратиться к Excel
                        var test = _excelApp.Workbooks.Count;
                        return true; // Excel жив
                    }
                    catch
                    {
                        // Excel был закрыт вручную
                        ReleaseExcelObjects();
                    }
                }

                string excelPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "MO_LookingForOnePoint.xlsm");

                if (!File.Exists(excelPath))
                {
                    ShowError("Excel-файл не найден:\n" + excelPath);
                    return false;
                }

                _excelApp = new Excel.Application();
                _workbook = _excelApp.Workbooks.Open(excelPath);
                _worksheet = _workbook.Sheets["Russian"];
                _excelApp.Visible = true;
                _worksheet.Activate();

                return true;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка инициализации Excel:\n" + ex.Message);
                return false;
            }
        }

        private void ReleaseExcelObjects()
        {
            try
            {
                if (_worksheet != null)
                {
                    Marshal.ReleaseComObject(_worksheet);
                    _worksheet = null;
                }

                if (_workbook != null)
                {
                    _workbook.Close(false);
                    Marshal.ReleaseComObject(_workbook);
                    _workbook = null;
                }

                if (_excelApp != null)
                {
                    _excelApp.Quit();
                    Marshal.ReleaseComObject(_excelApp);
                    _excelApp = null;
                }
            }
            catch { }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }


        private void PocketSearchForm_Load(object sender, EventArgs e)
        {
            comboBoxFunction.SelectedIndex = 0; 
            radioButtonMin.Checked = true;
        }

        private void groupBoxOutputData_Enter(object sender, EventArgs e)
        {

        }
    }
}
