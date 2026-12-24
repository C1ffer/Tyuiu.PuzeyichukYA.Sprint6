namespace Tyuiu.PuzeyichukYA.Sprint6.Task3.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonDone_PYA_Click(object sender, EventArgs e)
        {
            int[,] matrix =
            {
                { -19, -19,   1,  18,   7 },
                {   5,   3,  -4,  -6, -12 },
                { -15,   6,   2,   2, -14 },
                {  -9, -10,  15,  -5,  -6 },
                { -13, -15,  -9,   7,   1 }
            };

            for (int j = 0; j < 5; j++)
            {
                if (matrix[3, j] % 2 == 0)
                {
                    matrix[3, j] = 0;
                }
            }

            dataGridViewResult_PYA.Rows.Clear();
            dataGridViewResult_PYA.Columns.Clear();

            for (int j = 0; j < 5; j++)
            {
                dataGridViewResult_PYA.Columns.Add(
                    "Column" + j,
                    "Столбец " + (j + 1)
                );
            }

            for (int i = 0; i < 5; i++)
            {
                object[] row = new object[5];

                for (int j = 0; j < 5; j++)
                {
                    row[j] = matrix[i, j];
                }

                dataGridViewResult_PYA.Rows.Add(row);
            }
        }
    }
}