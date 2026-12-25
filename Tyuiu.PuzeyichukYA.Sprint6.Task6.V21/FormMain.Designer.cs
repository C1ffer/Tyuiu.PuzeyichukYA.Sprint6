namespace Tyuiu.PuzeyichukYA.Sprint6.Task6.V21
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
            buttonOpenFile_PYA = new Button();
            buttonExecute_PYA = new Button();
            labelIn_PYA = new Label();
            labelOut_PYA = new Label();
            textBoxIn_PYA = new TextBox();
            textBoxOut_PYA = new TextBox();
            openFileDialog_PYA = new OpenFileDialog();
            // 
            // buttonOpenFile_PYA
            // 
            buttonOpenFile_PYA.Location = new Point(32, 307);
            buttonOpenFile_PYA.Name = "buttonOpenFile_PYA";
            buttonOpenFile_PYA.Size = new Size(187, 29);
            buttonOpenFile_PYA.TabIndex = 0;
            buttonOpenFile_PYA.Text = "Открыть файл";
            buttonOpenFile_PYA.UseVisualStyleBackColor = true;
            // 
            // buttonExecute_PYA
            // 
            buttonExecute_PYA.Location = new Point(594, 307);
            buttonExecute_PYA.Name = "buttonExecute_PYA";
            buttonExecute_PYA.Size = new Size(211, 29);
            buttonExecute_PYA.TabIndex = 1;
            buttonExecute_PYA.Text = "Выполнить";
            buttonExecute_PYA.UseVisualStyleBackColor = true;
            // 
            // labelIn_PYA
            // 
            labelIn_PYA.AutoSize = true;
            labelIn_PYA.Location = new Point(32, 27);
            labelIn_PYA.Name = "labelIn_PYA";
            labelIn_PYA.Size = new Size(118, 20);
            labelIn_PYA.TabIndex = 2;
            labelIn_PYA.Text = "Исходный текст";
            // 
            // labelOut_PYA
            // 
            labelOut_PYA.AutoSize = true;
            labelOut_PYA.Location = new Point(720, 27);
            labelOut_PYA.Name = "labelOut_PYA";
            labelOut_PYA.Size = new Size(75, 20);
            labelOut_PYA.TabIndex = 3;
            labelOut_PYA.Text = "Результат";
            // 
            // textBoxIn_PYA
            // 
            textBoxIn_PYA.Location = new Point(5, 87);
            textBoxIn_PYA.Multiline = true;
            textBoxIn_PYA.Name = "textBoxIn_PYA";
            textBoxIn_PYA.ScrollBars = ScrollBars.Vertical;
            textBoxIn_PYA.Size = new Size(323, 170);
            textBoxIn_PYA.TabIndex = 4;
            // 
            // textBoxOut_PYA
            // 
            textBoxOut_PYA.Location = new Point(483, 87);
            textBoxOut_PYA.Multiline = true;
            textBoxOut_PYA.Name = "textBoxOut_PYA";
            textBoxOut_PYA.ReadOnly = true;
            textBoxOut_PYA.ScrollBars = ScrollBars.Vertical;
            textBoxOut_PYA.Size = new Size(344, 170);
            textBoxOut_PYA.TabIndex = 5;
            // 
            // openFileDialog_PYA
            // 
            openFileDialog_PYA.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(886, 450);
            Controls.Add(textBoxOut_PYA);
            Controls.Add(textBoxIn_PYA);
            Controls.Add(labelOut_PYA);
            Controls.Add(labelIn_PYA);
            Controls.Add(buttonExecute_PYA);
            Controls.Add(buttonOpenFile_PYA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант 21 | Пузейчук Я.А.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOpenFile_PYA;
        private Button buttonExecute_PYA;
        private Label labelIn_PYA;
        private Label labelOut_PYA;
        private TextBox textBoxIn_PYA;
        private TextBox textBoxOut_PYA;
        private OpenFileDialog openFileDialog_PYA;
    }
}
