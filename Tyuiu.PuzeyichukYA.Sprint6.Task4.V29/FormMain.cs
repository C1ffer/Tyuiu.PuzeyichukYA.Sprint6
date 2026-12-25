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
        private Button button1;
        private Label label1;
        private TextBox textBox1;
    }
}