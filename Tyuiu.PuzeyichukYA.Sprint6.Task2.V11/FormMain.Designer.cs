namespace Tyuiu.PuzeyichukYA.Sprint6.Task2.V11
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
            buttonDone_PYA = new Button();
            labelExspression_PYA = new Label();
            dataGridViewResult_PYA = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PYA).BeginInit();
            SuspendLayout();
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(328, 137);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(99, 29);
            buttonDone_PYA.TabIndex = 0;
            buttonDone_PYA.Text = "Выполнить";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // labelExspression_PYA
            // 
            labelExspression_PYA.AutoSize = true;
            labelExspression_PYA.Location = new Point(201, 86);
            labelExspression_PYA.Name = "labelExspression_PYA";
            labelExspression_PYA.Size = new Size(371, 20);
            labelExspression_PYA.TabIndex = 1;
            labelExspression_PYA.Text = "F(x) = cos(x)/(x+1) - cos(x)*1,3 + 3x, x от -5 до 5, шаг 1";
            // 
            // dataGridViewResult_PYA
            // 
            dataGridViewResult_PYA.AllowUserToAddRows = false;
            dataGridViewResult_PYA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_PYA.Location = new Point(238, 203);
            dataGridViewResult_PYA.Name = "dataGridViewResult_PYA";
            dataGridViewResult_PYA.ReadOnly = true;
            dataGridViewResult_PYA.RowHeadersWidth = 51;
            dataGridViewResult_PYA.Size = new Size(300, 188);
            dataGridViewResult_PYA.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewResult_PYA);
            Controls.Add(labelExspression_PYA);
            Controls.Add(buttonDone_PYA);
            Name = "FormMain";
            Text = "Спринт #6 | Задание #2 | Вариант #11 | Выполнил: Пузейчук Я. А.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonDone_PYA;
        private Label labelExspression_PYA;
        private DataGridView dataGridViewResult_PYA;
    }
}
