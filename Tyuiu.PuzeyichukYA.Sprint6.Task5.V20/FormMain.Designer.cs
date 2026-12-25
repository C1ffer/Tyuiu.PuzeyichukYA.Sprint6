namespace Tyuiu.PuzeyichukYA.Sprint6.Task5.V20
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonDone_PYA = new Button();
            labelTask_PYA = new Label();
            dataGridViewResult_PYA = new DataGridView();
            chartResult_PYA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ColumnNumber_PYA = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PYA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_PYA).BeginInit();
            SuspendLayout();
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(18, 391);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(197, 29);
            buttonDone_PYA.TabIndex = 0;
            buttonDone_PYA.Text = "Выполнить";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // labelTask_PYA
            // 
            labelTask_PYA.AutoSize = true;
            labelTask_PYA.Location = new Point(-2, 20);
            labelTask_PYA.Name = "labelTask_PYA";
            labelTask_PYA.Size = new Size(396, 20);
            labelTask_PYA.TabIndex = 1;
            labelTask_PYA.Text = "Прочитать данные из файла. Вывести числа, кратные 2.";
            // 
            // dataGridViewResult_PYA
            // 
            dataGridViewResult_PYA.AllowUserToAddRows = false;
            dataGridViewResult_PYA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_PYA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_PYA.Columns.AddRange(new DataGridViewColumn[] { ColumnNumber_PYA });
            dataGridViewResult_PYA.Location = new Point(12, 58);
            dataGridViewResult_PYA.Name = "dataGridViewResult_PYA";
            dataGridViewResult_PYA.ReadOnly = true;
            dataGridViewResult_PYA.RowHeadersWidth = 51;
            dataGridViewResult_PYA.Size = new Size(364, 306);
            dataGridViewResult_PYA.TabIndex = 2;
            dataGridViewResult_PYA.CellContentClick += dataGridViewResult_PYA_CellContentClick;
            // 
            // chartResult_PYA
            // 
            chartArea5.Name = "ChartArea1";
            chartResult_PYA.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            chartResult_PYA.Legends.Add(legend5);
            chartResult_PYA.Location = new Point(400, 20);
            chartResult_PYA.Name = "chartResult_PYA";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            chartResult_PYA.Series.Add(series5);
            chartResult_PYA.Size = new Size(375, 375);
            chartResult_PYA.TabIndex = 3;
            // 
            // ColumnNumber_PYA
            // 
            ColumnNumber_PYA.HeaderText = "Число, кратное 2";
            ColumnNumber_PYA.MinimumWidth = 6;
            ColumnNumber_PYA.Name = "ColumnNumber_PYA";
            ColumnNumber_PYA.ReadOnly = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chartResult_PYA);
            Controls.Add(dataGridViewResult_PYA);
            Controls.Add(labelTask_PYA);
            Controls.Add(buttonDone_PYA);
            Name = "FormMain";
            Text = "Спринт #6 \\| Задание #5 \\| Вариант #20 \\| Выполнил: Пузейчук Я. А.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PYA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonDone_PYA;
        private Label labelTask_PYA;
        private DataGridView dataGridViewResult_PYA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_PYA;
        private DataGridViewTextBoxColumn ColumnNumber_PYA;
    }
}
