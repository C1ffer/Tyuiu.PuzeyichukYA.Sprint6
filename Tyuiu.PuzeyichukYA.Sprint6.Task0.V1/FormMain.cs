using Tyuiu.PuzeyichukYA.Sprint6.Task0.V1.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task0.V1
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
            int x = 3;
            double res = ds.Calculate(x);
            textBoxResult_PYA.Text = res.ToString();
        }
    }
}