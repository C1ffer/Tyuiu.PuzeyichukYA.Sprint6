namespace Tyuiu.PuzeyichukYA.Sprint6.Task1.V12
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
            textBoxResult_PYA = new TextBox();
            labelExspression_PYA = new Label();
            SuspendLayout();
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(309, 172);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(101, 29);
            buttonDone_PYA.TabIndex = 0;
            buttonDone_PYA.Text = "Выполнить\r\n";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // textBoxResult_PYA
            // 
            textBoxResult_PYA.BackColor = SystemColors.Info;
            textBoxResult_PYA.Location = new Point(267, 207);
            textBoxResult_PYA.Multiline = true;
            textBoxResult_PYA.Name = "textBoxResult_PYA";
            textBoxResult_PYA.ReadOnly = true;
            textBoxResult_PYA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_PYA.Size = new Size(184, 85);
            textBoxResult_PYA.TabIndex = 1;
            // 
            // labelExspression_PYA
            // 
            labelExspression_PYA.AutoSize = true;
            labelExspression_PYA.ForeColor = SystemColors.InfoText;
            labelExspression_PYA.Location = new Point(185, 130);
            labelExspression_PYA.Name = "labelExspression_PYA";
            labelExspression_PYA.Size = new Size(370, 20);
            labelExspression_PYA.TabIndex = 2;
            labelExspression_PYA.Text = "F(x) = sin(x) + (cos(x)+1)/(2-x) + 2x, x от -5 до 5, шаг 1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(800, 450);
            Controls.Add(labelExspression_PYA);
            Controls.Add(textBoxResult_PYA);
            Controls.Add(buttonDone_PYA);
            Name = "FormMain";
            Text = "Спринт #6 | Задание #1 | Вариант #12 | Выполнил: Пузейчук Я. А.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonDone_PYA;
        private TextBox textBoxResult_PYA;
        private Label labelExspression_PYA;
    }
}
