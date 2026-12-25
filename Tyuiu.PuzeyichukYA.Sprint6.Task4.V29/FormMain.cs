using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PuzeyichukYA.Sprint6.Task4.V29.Lib;
namespace Tyuiu.PuzeyichukYA.Sprint6.Task4.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void buttonDone_PYA_Click(object sender, EventArgs e)
        {
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            textBoxResult_PYA.Text = "";
            chartResult_PYA.Series.Clear();
            Series series = chartResult_PYA.Series.Add("F(x)");
            series.ChartType = SeriesChartType.Line;

            for (int i = 0; i < res.Length; i++)
            {
                int x = startValue + i;
                textBoxResult_PYA.Text += "x = " + x + ", F(x) = " + res[i] + Environment.NewLine;
                series.Points.AddXY(x, res[i]);
            }

            using (StreamWriter writer = new StreamWriter("OutPutFileTask4V29.txt"))
            {
                for (int i = 0; i < res.Length; i++)
                {
                    writer.WriteLine("x = " + (startValue + i) + ", F(x) = " + res[i]);
                }
            }
        }

        private void InitializeComponent()
        {
            ChartArea chartArea3 = new ChartArea();
            Legend legend3 = new Legend();
            Series series3 = new Series();
            buttonDone_PYA = new Button();
            textBoxResult_PYA = new TextBox();
            labelExspression_PYA = new Label();
            chartResult_PYA = new Chart();
            ((System.ComponentModel.ISupportInitialize)chartResult_PYA).BeginInit();
            SuspendLayout();
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(12, 454);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(203, 59);
            buttonDone_PYA.TabIndex = 0;
            buttonDone_PYA.Text = "Выполнить";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // textBoxResult_PYA
            // 
            textBoxResult_PYA.Location = new Point(12, 55);
            textBoxResult_PYA.Multiline = true;
            textBoxResult_PYA.Name = "textBoxResult_PYA";
            textBoxResult_PYA.ReadOnly = true;
            textBoxResult_PYA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_PYA.Size = new Size(393, 375);
            textBoxResult_PYA.TabIndex = 1;
            // 
            // labelExspression_PYA
            // 
            labelExspression_PYA.AutoSize = true;
            labelExspression_PYA.Location = new Point(12, 9);
            labelExspression_PYA.Name = "labelExspression_PYA";
            labelExspression_PYA.Size = new Size(342, 20);
            labelExspression_PYA.TabIndex = 2;
            labelExspression_PYA.Text = "F(x) = (2x-3)/(cos(x)-2x) + 5x-6, x от -5 до 5, шаг 1";
            // 
            // chartResult_PYA
            // 
            chartArea3.Name = "ChartArea1";
            chartResult_PYA.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chartResult_PYA.Legends.Add(legend3);
            chartResult_PYA.Location = new Point(472, 55);
            chartResult_PYA.Name = "chartResult_PYA";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartResult_PYA.Series.Add(series3);
            chartResult_PYA.Size = new Size(375, 375);
            chartResult_PYA.TabIndex = 3;
            chartResult_PYA.Text = "chart1";
            // 
            // FormMain
            // 
            ClientSize = new Size(975, 537);
            Controls.Add(chartResult_PYA);
            Controls.Add(labelExspression_PYA);
            Controls.Add(textBoxResult_PYA);
            Controls.Add(buttonDone_PYA);
            Name = "FormMain";
            Text = "Спринт #6 | Задание #4 | Вариант #29 | Выполнил: Пузейчук Я. А.";
            ((System.ComponentModel.ISupportInitialize)chartResult_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private Button buttonDone_PYA;
        private TextBox textBoxResult_PYA;
        private Label labelExspression_PYA;
        private Chart chartResult_PYA;
    }
}