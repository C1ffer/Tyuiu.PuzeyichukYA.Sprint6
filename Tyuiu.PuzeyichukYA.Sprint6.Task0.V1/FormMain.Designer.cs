namespace Tyuiu.PuzeyichukYA.Sprint6.Task0.V1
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
            labelExspression_PYA = new Label();
            textBoxResult_PYA = new TextBox();
            buttonDone_PYA = new Button();
            SuspendLayout();
            // 
            // labelExspression_PYA
            // 
            labelExspression_PYA.AutoSize = true;
            labelExspression_PYA.Location = new Point(366, 149);
            labelExspression_PYA.Name = "labelExspression_PYA";
            labelExspression_PYA.Size = new Size(204, 20);
            labelExspression_PYA.TabIndex = 0;
            labelExspression_PYA.Text = "y(x) = x / (x^3 + 2), при x = 3\r\n";
            // 
            // textBoxResult_PYA
            // 
            textBoxResult_PYA.BackColor = Color.IndianRed;
            textBoxResult_PYA.Location = new Point(400, 233);
            textBoxResult_PYA.Multiline = true;
            textBoxResult_PYA.Name = "textBoxResult_PYA";
            textBoxResult_PYA.ReadOnly = true;
            textBoxResult_PYA.Size = new Size(147, 34);
            textBoxResult_PYA.TabIndex = 1;
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(411, 187);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(119, 29);
            buttonDone_PYA.TabIndex = 2;
            buttonDone_PYA.Text = "Выполнить\r\n";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 618);
            Controls.Add(buttonDone_PYA);
            Controls.Add(textBoxResult_PYA);
            Controls.Add(labelExspression_PYA);
            Name = "FormMain";
            Text = "Спринт #6 | Задание #0 | Вариант #1 | Выполнил: Пузейчук Я. А.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelExspression_PYA;
        private TextBox textBoxResult_PYA;
        private Button buttonDone_PYA;
    }
}
