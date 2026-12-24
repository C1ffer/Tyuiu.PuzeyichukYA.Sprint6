using Tyuiu.PuzeyichukYA.Sprint6.Task2.V11.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task2.V11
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

            dataGridViewResult_PYA.ColumnCount = 2;
            dataGridViewResult_PYA.RowCount = res.Length;
            dataGridViewResult_PYA.Columns[0].HeaderText = "x";
            dataGridViewResult_PYA.Columns[1].HeaderText = "F(x)";

            for (int i = 0; i < res.Length; i++)
            {
                dataGridViewResult_PYA.Rows[i].Cells[0].Value = startValue + i;
                dataGridViewResult_PYA.Rows[i].Cells[1].Value = res[i];
            }
        }
    }
}