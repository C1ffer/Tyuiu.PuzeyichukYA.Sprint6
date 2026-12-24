namespace Tyuiu.PuzeyichukYA.Sprint6.Task3.V18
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
            labelTask_PYA = new Label();
            dataGridViewResult_PYA = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PYA).BeginInit();
            SuspendLayout();
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(354, 124);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(97, 29);
            buttonDone_PYA.TabIndex = 0;
            buttonDone_PYA.Text = "Выполнить";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // labelTask_PYA
            // 
            labelTask_PYA.AutoSize = true;
            labelTask_PYA.Location = new Point(239, 47);
            labelTask_PYA.Name = "labelTask_PYA";
            labelTask_PYA.Size = new Size(361, 20);
            labelTask_PYA.TabIndex = 1;
            labelTask_PYA.Text = "Заменить чётные элементы четвёртой строки на 0";
            // 
            // dataGridViewResult_PYA
            // 
            dataGridViewResult_PYA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_PYA.Location = new Point(167, 159);
            dataGridViewResult_PYA.Name = "dataGridViewResult_PYA";
            dataGridViewResult_PYA.RowHeadersWidth = 51;
            dataGridViewResult_PYA.Size = new Size(473, 279);
            dataGridViewResult_PYA.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewResult_PYA);
            Controls.Add(labelTask_PYA);
            Controls.Add(buttonDone_PYA);
            Name = "FormMain";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonDone_PYA;
        private Label labelTask_PYA;
        private DataGridView dataGridViewResult_PYA;
    }
}
