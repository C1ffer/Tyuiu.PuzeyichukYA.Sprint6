using Tyuiu.PuzeyichukYA.Sprint6.Task1.V12.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task1.V12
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
            for (int i = 0; i < res.Length; i++)
            {
                textBoxResult_PYA.Text += "x = " + (startValue + i) + ", F(x) = " + res[i] + Environment.NewLine;
            }
        }
    }
}