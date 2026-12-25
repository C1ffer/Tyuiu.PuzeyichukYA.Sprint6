using System.Xml.Linq;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task4.V29
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelTask_PYA;
        private System.Windows.Forms.Button buttonDone_PYA;
        private System.Windows.Forms.TextBox textBoxResult_PYA;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTask_PYA = new Label();
            buttonDone_PYA = new Button();
            textBoxResult_PYA = new TextBox();
            SuspendLayout();
            // 
            // labelTask_PYA
            // 
            labelTask_PYA.AutoSize = true;
            labelTask_PYA.Location = new Point(30, 9);
            labelTask_PYA.Name = "labelTask_PYA";
            labelTask_PYA.Size = new Size(245, 40);
            labelTask_PYA.TabIndex = 0;
            labelTask_PYA.Text = "F(x) = (2x - 3) / (cos(x) - 2x) + 5x - 6\r\nДиапазон: [-5; 5], шаг: 1";
            // 
            // buttonDone_PYA
            // 
            buttonDone_PYA.Location = new Point(30, 62);
            buttonDone_PYA.Margin = new Padding(3, 4, 3, 4);
            buttonDone_PYA.Name = "buttonDone_PYA";
            buttonDone_PYA.Size = new Size(290, 50);
            buttonDone_PYA.TabIndex = 1;
            buttonDone_PYA.Text = "Выполнить";
            buttonDone_PYA.UseVisualStyleBackColor = true;
            buttonDone_PYA.Click += buttonDone_PYA_Click;
            // 
            // textBoxResult_PYA
            // 
            textBoxResult_PYA.Font = new Font("Consolas", 10F);
            textBoxResult_PYA.Location = new Point(30, 134);
            textBoxResult_PYA.Margin = new Padding(3, 4, 3, 4);
            textBoxResult_PYA.Multiline = true;
            textBoxResult_PYA.Name = "textBoxResult_PYA";
            textBoxResult_PYA.ReadOnly = true;
            textBoxResult_PYA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_PYA.Size = new Size(221, 398);
            textBoxResult_PYA.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(textBoxResult_PYA);
            Controls.Add(buttonDone_PYA);
            Controls.Add(labelTask_PYA);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint6 Task4 Variant29";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}