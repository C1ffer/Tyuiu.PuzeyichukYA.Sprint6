#nullable disable
namespace Tyuiu.PuzeyichukYA.Sprint6.Task4.V29
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelExspression_PYA = new Label();
            textBoxResult_PYA = new TextBox();
            buttonDone_PYA = new Button();
            chartResult_PYA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea_PYA = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            ((System.ComponentModel.ISupportInitialize)chartResult_PYA).BeginInit();
            SuspendLayout();
            // 
            // labelExspression_PYA
            // 
            labelExspression_PYA.AutoSize = true;
            labelExspression_PYA.Location = new Point(20, 20);
            labelExspression_PYA.Name = "labelExspression_PYA";
            labelExspression_PYA.Size = new Size(350, 20);
            labelExspression_PYA.Text = "F(x) = (2x-3)/(cos(x)-2x) + 5x-6, x от -5 до 5, шаг 1";
            // 
            // textBoxResult_PYA
            // 
            textBoxResult_PYA.Location = new Point(20, 200);
            textBoxResult_PYA.Multiline = true;
            textBoxResult_PYA.Name = "textBoxResult_PYA";
            textBoxResult_PYA.ReadOnly = true;
            textBoxResult_PYA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_PYA.Size = new Size(180, 300);
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(20, 60);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(180, 35);
            buttonDone_PYA.Text = "Выполнить";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // chartResult_PYA
            // 
            chartArea_PYA.Name = "ChartArea1";
            chartResult_PYA.ChartAreas.Add(chartArea_PYA);
            chartResult_PYA.Location = new Point(220, 200);
            chartResult_PYA.Name = "chartResult_PYA";
            chartResult_PYA.Size = new Size(400, 300);
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 530);
            Controls.Add(chartResult_PYA);
            Controls.Add(buttonDone_PYA);
            Controls.Add(textBoxResult_PYA);
            Controls.Add(labelExspression_PYA);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #4 | Вариант #29 | Выполнил: Пузейчук Я. А.";
            ((System.ComponentModel.ISupportInitialize)chartResult_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelExspression_PYA;
        private TextBox textBoxResult_PYA;
        private Button buttonDone_PYA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_PYA;
    }
}