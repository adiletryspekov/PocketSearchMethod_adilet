namespace PocketSearchMethod_adilet
{
    partial class PocketSearchForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonSetPoints = new System.Windows.Forms.Button();
            this.buttonDrawGraph = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.groupBoxInputData = new System.Windows.Forms.GroupBox();
            this.textBoxMaxTime = new System.Windows.Forms.TextBox();
            this.textBoxMaxIterations = new System.Windows.Forms.TextBox();
            this.textBoxR = new System.Windows.Forms.TextBox();
            this.textBoxStepSize = new System.Windows.Forms.TextBox();
            this.textBoxTolerance = new System.Windows.Forms.TextBox();
            this.textBoxStartX = new System.Windows.Forms.TextBox();
            this.comboBoxFunction = new System.Windows.Forms.ComboBox();
            this.labelMaxTime = new System.Windows.Forms.Label();
            this.labelMaxIterations = new System.Windows.Forms.Label();
            this.labelStepSize = new System.Windows.Forms.Label();
            this.labelR = new System.Windows.Forms.Label();
            this.labelTolerance = new System.Windows.Forms.Label();
            this.labelStartX0 = new System.Windows.Forms.Label();
            this.labelFunction = new System.Windows.Forms.Label();
            this.labelFInaccuracy = new System.Windows.Forms.Label();
            this.groupBoxOutputData = new System.Windows.Forms.GroupBox();
            this.textBoxElapsedTime = new System.Windows.Forms.TextBox();
            this.textBoxNumberOfIteration = new System.Windows.Forms.TextBox();
            this.textBoxFInaccuracy = new System.Windows.Forms.TextBox();
            this.textBoxFx = new System.Windows.Forms.TextBox();
            this.labelElapsedTime = new System.Windows.Forms.Label();
            this.textBoxOptimalX = new System.Windows.Forms.TextBox();
            this.labelNumberOfIteration = new System.Windows.Forms.Label();
            this.labelFx = new System.Windows.Forms.Label();
            this.labelOptimalX = new System.Windows.Forms.Label();
            this.buttonRunPocket = new System.Windows.Forms.Button();
            this.textBoxValidation = new System.Windows.Forms.TextBox();
            this.labelFxMinusFxPlusTolerance = new System.Windows.Forms.Label();
            this.groupBoxValidation = new System.Windows.Forms.GroupBox();
            this.textBoxFxMinusFxMinusTolerance = new System.Windows.Forms.TextBox();
            this.textBoxFxMinusFxPlusTolerance = new System.Windows.Forms.TextBox();
            this.textBoxFxMinusTolerance = new System.Windows.Forms.TextBox();
            this.textBoxFxPlusTolerance = new System.Windows.Forms.TextBox();
            this.labelFxMinusFxMinusTolerance = new System.Windows.Forms.Label();
            this.labelFxMinusTolerance = new System.Windows.Forms.Label();
            this.labelFxPlusTolerance = new System.Windows.Forms.Label();
            this.buttonTutorial = new System.Windows.Forms.Button();
            this.buttonClearOutputs = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButtonMax = new System.Windows.Forms.RadioButton();
            this.radioButtonMin = new System.Windows.Forms.RadioButton();
            this.groupBoxInputData.SuspendLayout();
            this.groupBoxOutputData.SuspendLayout();
            this.groupBoxValidation.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonSetPoints
            // 
            this.buttonSetPoints.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSetPoints.Location = new System.Drawing.Point(133, 534);
            this.buttonSetPoints.Name = "buttonSetPoints";
            this.buttonSetPoints.Size = new System.Drawing.Size(389, 39);
            this.buttonSetPoints.TabIndex = 27;
            this.buttonSetPoints.Text = "Установить начальную точку по графику";
            this.buttonSetPoints.UseVisualStyleBackColor = true;
            this.buttonSetPoints.Click += new System.EventHandler(this.buttonSetPoints_Click);
            // 
            // buttonDrawGraph
            // 
            this.buttonDrawGraph.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDrawGraph.Location = new System.Drawing.Point(133, 481);
            this.buttonDrawGraph.Name = "buttonDrawGraph";
            this.buttonDrawGraph.Size = new System.Drawing.Size(389, 39);
            this.buttonDrawGraph.TabIndex = 26;
            this.buttonDrawGraph.Text = "Построить график";
            this.buttonDrawGraph.UseVisualStyleBackColor = true;
            this.buttonDrawGraph.Click += new System.EventHandler(this.buttonDrawGraph_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(315, 19);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(790, 22);
            this.labelTitle.TabIndex = 24;
            this.labelTitle.Text = "Система для поиска экстремумов целевой функции методом поразрядного поиска";
            // 
            // groupBoxInputData
            // 
            this.groupBoxInputData.Controls.Add(this.textBoxMaxTime);
            this.groupBoxInputData.Controls.Add(this.textBoxMaxIterations);
            this.groupBoxInputData.Controls.Add(this.textBoxR);
            this.groupBoxInputData.Controls.Add(this.textBoxStepSize);
            this.groupBoxInputData.Controls.Add(this.textBoxTolerance);
            this.groupBoxInputData.Controls.Add(this.textBoxStartX);
            this.groupBoxInputData.Controls.Add(this.comboBoxFunction);
            this.groupBoxInputData.Controls.Add(this.labelMaxTime);
            this.groupBoxInputData.Controls.Add(this.labelMaxIterations);
            this.groupBoxInputData.Controls.Add(this.labelStepSize);
            this.groupBoxInputData.Controls.Add(this.labelR);
            this.groupBoxInputData.Controls.Add(this.labelTolerance);
            this.groupBoxInputData.Controls.Add(this.labelStartX0);
            this.groupBoxInputData.Controls.Add(this.labelFunction);
            this.groupBoxInputData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxInputData.Location = new System.Drawing.Point(11, 56);
            this.groupBoxInputData.Name = "groupBoxInputData";
            this.groupBoxInputData.Size = new System.Drawing.Size(658, 275);
            this.groupBoxInputData.TabIndex = 23;
            this.groupBoxInputData.TabStop = false;
            this.groupBoxInputData.Text = "Входные данные";
            // 
            // textBoxMaxTime
            // 
            this.textBoxMaxTime.Location = new System.Drawing.Point(279, 237);
            this.textBoxMaxTime.Name = "textBoxMaxTime";
            this.textBoxMaxTime.Size = new System.Drawing.Size(369, 24);
            this.textBoxMaxTime.TabIndex = 13;
            this.textBoxMaxTime.Text = "60";
            // 
            // textBoxMaxIterations
            // 
            this.textBoxMaxIterations.Location = new System.Drawing.Point(279, 202);
            this.textBoxMaxIterations.Name = "textBoxMaxIterations";
            this.textBoxMaxIterations.Size = new System.Drawing.Size(369, 24);
            this.textBoxMaxIterations.TabIndex = 12;
            this.textBoxMaxIterations.Text = "100";
            // 
            // textBoxR
            // 
            this.textBoxR.Location = new System.Drawing.Point(279, 167);
            this.textBoxR.Name = "textBoxR";
            this.textBoxR.Size = new System.Drawing.Size(369, 24);
            this.textBoxR.TabIndex = 11;
            this.textBoxR.Text = "3";
            // 
            // textBoxStepSize
            // 
            this.textBoxStepSize.Location = new System.Drawing.Point(279, 132);
            this.textBoxStepSize.Name = "textBoxStepSize";
            this.textBoxStepSize.Size = new System.Drawing.Size(369, 24);
            this.textBoxStepSize.TabIndex = 10;
            this.textBoxStepSize.Text = "0.1";
            // 
            // textBoxTolerance
            // 
            this.textBoxTolerance.Location = new System.Drawing.Point(279, 97);
            this.textBoxTolerance.Name = "textBoxTolerance";
            this.textBoxTolerance.Size = new System.Drawing.Size(369, 24);
            this.textBoxTolerance.TabIndex = 9;
            this.textBoxTolerance.Text = "1e-28";
            // 
            // textBoxStartX
            // 
            this.textBoxStartX.Location = new System.Drawing.Point(279, 59);
            this.textBoxStartX.Name = "textBoxStartX";
            this.textBoxStartX.Size = new System.Drawing.Size(369, 24);
            this.textBoxStartX.TabIndex = 8;
            this.textBoxStartX.Text = "1";
            // 
            // comboBoxFunction
            // 
            this.comboBoxFunction.FormattingEnabled = true;
            this.comboBoxFunction.Items.AddRange(new object[] {
            "-(x^2)-10*x",
            "(x^2-2)^2",
            "x^3*cos(x)",
            "x^2-4*sin(x)"});
            this.comboBoxFunction.Location = new System.Drawing.Point(279, 27);
            this.comboBoxFunction.Name = "comboBoxFunction";
            this.comboBoxFunction.Size = new System.Drawing.Size(369, 26);
            this.comboBoxFunction.TabIndex = 7;
            // 
            // labelMaxTime
            // 
            this.labelMaxTime.AutoSize = true;
            this.labelMaxTime.Location = new System.Drawing.Point(6, 240);
            this.labelMaxTime.Name = "labelMaxTime";
            this.labelMaxTime.Size = new System.Drawing.Size(222, 18);
            this.labelMaxTime.TabIndex = 6;
            this.labelMaxTime.Text = "Количество времени (сек):";
            // 
            // labelMaxIterations
            // 
            this.labelMaxIterations.AutoSize = true;
            this.labelMaxIterations.Location = new System.Drawing.Point(6, 205);
            this.labelMaxIterations.Name = "labelMaxIterations";
            this.labelMaxIterations.Size = new System.Drawing.Size(183, 18);
            this.labelMaxIterations.TabIndex = 5;
            this.labelMaxIterations.Text = "Количество итераций:";
            // 
            // labelStepSize
            // 
            this.labelStepSize.AutoSize = true;
            this.labelStepSize.Location = new System.Drawing.Point(6, 135);
            this.labelStepSize.Name = "labelStepSize";
            this.labelStepSize.Size = new System.Drawing.Size(141, 18);
            this.labelStepSize.TabIndex = 4;
            this.labelStepSize.Text = "Шаг поиска (H0):";
            // 
            // labelR
            // 
            this.labelR.AutoSize = true;
            this.labelR.Location = new System.Drawing.Point(6, 170);
            this.labelR.Name = "labelR";
            this.labelR.Size = new System.Drawing.Size(107, 18);
            this.labelR.TabIndex = 3;
            this.labelR.Text = "Параметр R:";
            // 
            // labelTolerance
            // 
            this.labelTolerance.AutoSize = true;
            this.labelTolerance.Location = new System.Drawing.Point(6, 100);
            this.labelTolerance.Name = "labelTolerance";
            this.labelTolerance.Size = new System.Drawing.Size(209, 18);
            this.labelTolerance.TabIndex = 2;
            this.labelTolerance.Text = "Погрешность (Tolerance):";
            // 
            // labelStartX0
            // 
            this.labelStartX0.AutoSize = true;
            this.labelStartX0.Location = new System.Drawing.Point(6, 65);
            this.labelStartX0.Name = "labelStartX0";
            this.labelStartX0.Size = new System.Drawing.Size(171, 18);
            this.labelStartX0.TabIndex = 1;
            this.labelStartX0.Text = "Начальное точка x0:";
            // 
            // labelFunction
            // 
            this.labelFunction.AutoSize = true;
            this.labelFunction.Location = new System.Drawing.Point(6, 30);
            this.labelFunction.Name = "labelFunction";
            this.labelFunction.Size = new System.Drawing.Size(182, 18);
            this.labelFunction.TabIndex = 0;
            this.labelFunction.Text = "Целевая функция f(x):";
            // 
            // labelFInaccuracy
            // 
            this.labelFInaccuracy.AutoSize = true;
            this.labelFInaccuracy.Location = new System.Drawing.Point(6, 100);
            this.labelFInaccuracy.Name = "labelFInaccuracy";
            this.labelFInaccuracy.Size = new System.Drawing.Size(74, 18);
            this.labelFInaccuracy.TabIndex = 14;
            this.labelFInaccuracy.Text = "Abs(Hk):";
            // 
            // groupBoxOutputData
            // 
            this.groupBoxOutputData.Controls.Add(this.textBoxElapsedTime);
            this.groupBoxOutputData.Controls.Add(this.labelFInaccuracy);
            this.groupBoxOutputData.Controls.Add(this.textBoxNumberOfIteration);
            this.groupBoxOutputData.Controls.Add(this.textBoxFInaccuracy);
            this.groupBoxOutputData.Controls.Add(this.textBoxFx);
            this.groupBoxOutputData.Controls.Add(this.labelElapsedTime);
            this.groupBoxOutputData.Controls.Add(this.textBoxOptimalX);
            this.groupBoxOutputData.Controls.Add(this.labelNumberOfIteration);
            this.groupBoxOutputData.Controls.Add(this.labelFx);
            this.groupBoxOutputData.Controls.Add(this.labelOptimalX);
            this.groupBoxOutputData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxOutputData.Location = new System.Drawing.Point(687, 56);
            this.groupBoxOutputData.Name = "groupBoxOutputData";
            this.groupBoxOutputData.Size = new System.Drawing.Size(658, 209);
            this.groupBoxOutputData.TabIndex = 25;
            this.groupBoxOutputData.TabStop = false;
            this.groupBoxOutputData.Text = "Выходные данные:";
            this.groupBoxOutputData.Enter += new System.EventHandler(this.groupBoxOutputData_Enter);
            // 
            // textBoxElapsedTime
            // 
            this.textBoxElapsedTime.Location = new System.Drawing.Point(279, 164);
            this.textBoxElapsedTime.Name = "textBoxElapsedTime";
            this.textBoxElapsedTime.Size = new System.Drawing.Size(369, 24);
            this.textBoxElapsedTime.TabIndex = 18;
            // 
            // textBoxNumberOfIteration
            // 
            this.textBoxNumberOfIteration.Location = new System.Drawing.Point(279, 129);
            this.textBoxNumberOfIteration.Name = "textBoxNumberOfIteration";
            this.textBoxNumberOfIteration.Size = new System.Drawing.Size(369, 24);
            this.textBoxNumberOfIteration.TabIndex = 17;
            // 
            // textBoxFInaccuracy
            // 
            this.textBoxFInaccuracy.Location = new System.Drawing.Point(279, 94);
            this.textBoxFInaccuracy.Name = "textBoxFInaccuracy";
            this.textBoxFInaccuracy.Size = new System.Drawing.Size(369, 24);
            this.textBoxFInaccuracy.TabIndex = 16;
            // 
            // textBoxFx
            // 
            this.textBoxFx.Location = new System.Drawing.Point(279, 59);
            this.textBoxFx.Name = "textBoxFx";
            this.textBoxFx.Size = new System.Drawing.Size(369, 24);
            this.textBoxFx.TabIndex = 15;
            // 
            // labelElapsedTime
            // 
            this.labelElapsedTime.AutoSize = true;
            this.labelElapsedTime.Location = new System.Drawing.Point(6, 170);
            this.labelElapsedTime.Name = "labelElapsedTime";
            this.labelElapsedTime.Size = new System.Drawing.Size(169, 18);
            this.labelElapsedTime.TabIndex = 11;
            this.labelElapsedTime.Text = "Выполнено за (сек):";
            // 
            // textBoxOptimalX
            // 
            this.textBoxOptimalX.Location = new System.Drawing.Point(279, 24);
            this.textBoxOptimalX.Name = "textBoxOptimalX";
            this.textBoxOptimalX.Size = new System.Drawing.Size(369, 24);
            this.textBoxOptimalX.TabIndex = 14;
            // 
            // labelNumberOfIteration
            // 
            this.labelNumberOfIteration.AutoSize = true;
            this.labelNumberOfIteration.Location = new System.Drawing.Point(6, 135);
            this.labelNumberOfIteration.Name = "labelNumberOfIteration";
            this.labelNumberOfIteration.Size = new System.Drawing.Size(141, 18);
            this.labelNumberOfIteration.TabIndex = 9;
            this.labelNumberOfIteration.Text = "Номер итерации:";
            // 
            // labelFx
            // 
            this.labelFx.AutoSize = true;
            this.labelFx.Location = new System.Drawing.Point(6, 65);
            this.labelFx.Name = "labelFx";
            this.labelFx.Size = new System.Drawing.Size(210, 18);
            this.labelFx.TabIndex = 7;
            this.labelFx.Text = "Значение функции в f(x*):";
            // 
            // labelOptimalX
            // 
            this.labelOptimalX.AutoSize = true;
            this.labelOptimalX.Location = new System.Drawing.Point(6, 30);
            this.labelOptimalX.Name = "labelOptimalX";
            this.labelOptimalX.Size = new System.Drawing.Size(189, 18);
            this.labelOptimalX.TabIndex = 6;
            this.labelOptimalX.Text = "Оптимальная точка x*:";
            // 
            // buttonRunPocket
            // 
            this.buttonRunPocket.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRunPocket.Location = new System.Drawing.Point(133, 429);
            this.buttonRunPocket.Name = "buttonRunPocket";
            this.buttonRunPocket.Size = new System.Drawing.Size(389, 39);
            this.buttonRunPocket.TabIndex = 31;
            this.buttonRunPocket.Text = "Поиск экстремума функции";
            this.buttonRunPocket.UseVisualStyleBackColor = true;
            this.buttonRunPocket.Click += new System.EventHandler(this.buttonRunPocket_Click);
            // 
            // textBoxValidation
            // 
            this.textBoxValidation.Location = new System.Drawing.Point(9, 170);
            this.textBoxValidation.Multiline = true;
            this.textBoxValidation.Name = "textBoxValidation";
            this.textBoxValidation.Size = new System.Drawing.Size(639, 216);
            this.textBoxValidation.TabIndex = 18;
            // 
            // labelFxMinusFxPlusTolerance
            // 
            this.labelFxMinusFxPlusTolerance.AutoSize = true;
            this.labelFxMinusFxPlusTolerance.Location = new System.Drawing.Point(6, 100);
            this.labelFxMinusFxPlusTolerance.Name = "labelFxMinusFxPlusTolerance";
            this.labelFxMinusFxPlusTolerance.Size = new System.Drawing.Size(173, 18);
            this.labelFxMinusFxPlusTolerance.TabIndex = 14;
            this.labelFxMinusFxPlusTolerance.Text = "f(x*) - (x*+Tolerance):";
            // 
            // groupBoxValidation
            // 
            this.groupBoxValidation.Controls.Add(this.textBoxValidation);
            this.groupBoxValidation.Controls.Add(this.labelFxMinusFxPlusTolerance);
            this.groupBoxValidation.Controls.Add(this.textBoxFxMinusFxMinusTolerance);
            this.groupBoxValidation.Controls.Add(this.textBoxFxMinusFxPlusTolerance);
            this.groupBoxValidation.Controls.Add(this.textBoxFxMinusTolerance);
            this.groupBoxValidation.Controls.Add(this.textBoxFxPlusTolerance);
            this.groupBoxValidation.Controls.Add(this.labelFxMinusFxMinusTolerance);
            this.groupBoxValidation.Controls.Add(this.labelFxMinusTolerance);
            this.groupBoxValidation.Controls.Add(this.labelFxPlusTolerance);
            this.groupBoxValidation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxValidation.Location = new System.Drawing.Point(687, 281);
            this.groupBoxValidation.Name = "groupBoxValidation";
            this.groupBoxValidation.Size = new System.Drawing.Size(658, 392);
            this.groupBoxValidation.TabIndex = 30;
            this.groupBoxValidation.TabStop = false;
            this.groupBoxValidation.Text = "Валидация выходных данных";
            // 
            // textBoxFxMinusFxMinusTolerance
            // 
            this.textBoxFxMinusFxMinusTolerance.Location = new System.Drawing.Point(242, 132);
            this.textBoxFxMinusFxMinusTolerance.Name = "textBoxFxMinusFxMinusTolerance";
            this.textBoxFxMinusFxMinusTolerance.Size = new System.Drawing.Size(406, 24);
            this.textBoxFxMinusFxMinusTolerance.TabIndex = 17;
            // 
            // textBoxFxMinusFxPlusTolerance
            // 
            this.textBoxFxMinusFxPlusTolerance.Location = new System.Drawing.Point(242, 97);
            this.textBoxFxMinusFxPlusTolerance.Name = "textBoxFxMinusFxPlusTolerance";
            this.textBoxFxMinusFxPlusTolerance.Size = new System.Drawing.Size(406, 24);
            this.textBoxFxMinusFxPlusTolerance.TabIndex = 16;
            // 
            // textBoxFxMinusTolerance
            // 
            this.textBoxFxMinusTolerance.Location = new System.Drawing.Point(242, 62);
            this.textBoxFxMinusTolerance.Name = "textBoxFxMinusTolerance";
            this.textBoxFxMinusTolerance.Size = new System.Drawing.Size(406, 24);
            this.textBoxFxMinusTolerance.TabIndex = 15;
            // 
            // textBoxFxPlusTolerance
            // 
            this.textBoxFxPlusTolerance.Location = new System.Drawing.Point(242, 27);
            this.textBoxFxPlusTolerance.Name = "textBoxFxPlusTolerance";
            this.textBoxFxPlusTolerance.Size = new System.Drawing.Size(406, 24);
            this.textBoxFxPlusTolerance.TabIndex = 14;
            // 
            // labelFxMinusFxMinusTolerance
            // 
            this.labelFxMinusFxMinusTolerance.AutoSize = true;
            this.labelFxMinusFxMinusTolerance.Location = new System.Drawing.Point(6, 135);
            this.labelFxMinusFxMinusTolerance.Name = "labelFxMinusFxMinusTolerance";
            this.labelFxMinusFxMinusTolerance.Size = new System.Drawing.Size(179, 18);
            this.labelFxMinusFxMinusTolerance.TabIndex = 9;
            this.labelFxMinusFxMinusTolerance.Text = "f(x*) - (x* - Tolerance):";
            // 
            // labelFxMinusTolerance
            // 
            this.labelFxMinusTolerance.AutoSize = true;
            this.labelFxMinusTolerance.Location = new System.Drawing.Point(6, 65);
            this.labelFxMinusTolerance.Name = "labelFxMinusTolerance";
            this.labelFxMinusTolerance.Size = new System.Drawing.Size(136, 18);
            this.labelFxMinusTolerance.TabIndex = 7;
            this.labelFxMinusTolerance.Text = "f(x* - Tolerance):";
            // 
            // labelFxPlusTolerance
            // 
            this.labelFxPlusTolerance.AutoSize = true;
            this.labelFxPlusTolerance.Location = new System.Drawing.Point(6, 30);
            this.labelFxPlusTolerance.Name = "labelFxPlusTolerance";
            this.labelFxPlusTolerance.Size = new System.Drawing.Size(140, 18);
            this.labelFxPlusTolerance.TabIndex = 6;
            this.labelFxPlusTolerance.Text = "f(x* + Tolerance):";
            // 
            // buttonTutorial
            // 
            this.buttonTutorial.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTutorial.Location = new System.Drawing.Point(133, 586);
            this.buttonTutorial.Name = "buttonTutorial";
            this.buttonTutorial.Size = new System.Drawing.Size(389, 39);
            this.buttonTutorial.TabIndex = 28;
            this.buttonTutorial.Text = "Инструкция";
            this.buttonTutorial.UseVisualStyleBackColor = true;
            this.buttonTutorial.Click += new System.EventHandler(this.buttonTutorial_Click);
            // 
            // buttonClearOutputs
            // 
            this.buttonClearOutputs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonClearOutputs.Location = new System.Drawing.Point(133, 634);
            this.buttonClearOutputs.Name = "buttonClearOutputs";
            this.buttonClearOutputs.Size = new System.Drawing.Size(389, 39);
            this.buttonClearOutputs.TabIndex = 29;
            this.buttonClearOutputs.Text = "Очистить поля";
            this.buttonClearOutputs.UseVisualStyleBackColor = true;
            this.buttonClearOutputs.Click += new System.EventHandler(this.buttonClearOutputs_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButtonMax);
            this.groupBox1.Controls.Add(this.radioButtonMin);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(154, 350);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(347, 73);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Искомый тип экстремума";
            // 
            // radioButtonMax
            // 
            this.radioButtonMax.AutoSize = true;
            this.radioButtonMax.Location = new System.Drawing.Point(165, 31);
            this.radioButtonMax.Name = "radioButtonMax";
            this.radioButtonMax.Size = new System.Drawing.Size(111, 22);
            this.radioButtonMax.TabIndex = 1;
            this.radioButtonMax.TabStop = true;
            this.radioButtonMax.Text = "Максимум";
            this.radioButtonMax.UseVisualStyleBackColor = true;
            // 
            // radioButtonMin
            // 
            this.radioButtonMin.AutoSize = true;
            this.radioButtonMin.Location = new System.Drawing.Point(12, 31);
            this.radioButtonMin.Name = "radioButtonMin";
            this.radioButtonMin.Size = new System.Drawing.Size(102, 22);
            this.radioButtonMin.TabIndex = 0;
            this.radioButtonMin.TabStop = true;
            this.radioButtonMin.Text = "Минимум";
            this.radioButtonMin.UseVisualStyleBackColor = true;
            // 
            // PocketSearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 685);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonSetPoints);
            this.Controls.Add(this.buttonDrawGraph);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.groupBoxInputData);
            this.Controls.Add(this.groupBoxOutputData);
            this.Controls.Add(this.buttonRunPocket);
            this.Controls.Add(this.groupBoxValidation);
            this.Controls.Add(this.buttonTutorial);
            this.Controls.Add(this.buttonClearOutputs);
            this.Name = "PocketSearchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "C#: PSM_Ryspekov_Adilet_SE-1-23";
            this.Load += new System.EventHandler(this.PocketSearchForm_Load);
            this.groupBoxInputData.ResumeLayout(false);
            this.groupBoxInputData.PerformLayout();
            this.groupBoxOutputData.ResumeLayout(false);
            this.groupBoxOutputData.PerformLayout();
            this.groupBoxValidation.ResumeLayout(false);
            this.groupBoxValidation.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSetPoints;
        private System.Windows.Forms.Button buttonDrawGraph;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupBoxInputData;
        private System.Windows.Forms.TextBox textBoxMaxTime;
        private System.Windows.Forms.TextBox textBoxMaxIterations;
        private System.Windows.Forms.TextBox textBoxR;
        private System.Windows.Forms.TextBox textBoxStepSize;
        private System.Windows.Forms.TextBox textBoxTolerance;
        private System.Windows.Forms.TextBox textBoxStartX;
        private System.Windows.Forms.ComboBox comboBoxFunction;
        private System.Windows.Forms.Label labelMaxTime;
        private System.Windows.Forms.Label labelMaxIterations;
        private System.Windows.Forms.Label labelStepSize;
        private System.Windows.Forms.Label labelR;
        private System.Windows.Forms.Label labelTolerance;
        private System.Windows.Forms.Label labelStartX0;
        private System.Windows.Forms.Label labelFunction;
        private System.Windows.Forms.Label labelFInaccuracy;
        private System.Windows.Forms.GroupBox groupBoxOutputData;
        private System.Windows.Forms.TextBox textBoxElapsedTime;
        private System.Windows.Forms.TextBox textBoxNumberOfIteration;
        private System.Windows.Forms.TextBox textBoxFInaccuracy;
        private System.Windows.Forms.TextBox textBoxFx;
        private System.Windows.Forms.Label labelElapsedTime;
        private System.Windows.Forms.TextBox textBoxOptimalX;
        private System.Windows.Forms.Label labelNumberOfIteration;
        private System.Windows.Forms.Label labelFx;
        private System.Windows.Forms.Label labelOptimalX;
        private System.Windows.Forms.Button buttonRunPocket;
        private System.Windows.Forms.TextBox textBoxValidation;
        private System.Windows.Forms.Label labelFxMinusFxPlusTolerance;
        private System.Windows.Forms.GroupBox groupBoxValidation;
        private System.Windows.Forms.TextBox textBoxFxMinusFxMinusTolerance;
        private System.Windows.Forms.TextBox textBoxFxMinusFxPlusTolerance;
        private System.Windows.Forms.TextBox textBoxFxMinusTolerance;
        private System.Windows.Forms.TextBox textBoxFxPlusTolerance;
        private System.Windows.Forms.Label labelFxMinusFxMinusTolerance;
        private System.Windows.Forms.Label labelFxMinusTolerance;
        private System.Windows.Forms.Label labelFxPlusTolerance;
        private System.Windows.Forms.Button buttonTutorial;
        private System.Windows.Forms.Button buttonClearOutputs;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButtonMax;
        private System.Windows.Forms.RadioButton radioButtonMin;
    }
}

