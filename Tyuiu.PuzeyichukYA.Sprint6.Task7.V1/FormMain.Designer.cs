namespace Tyuiu.PuzeyichukYA.Sprint6.Task7.V1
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
            buttonSaveFile_PYA = new Button();
            labelIn_PYA = new Label();
            labelOut_PYA = new Label();
            dataGridViewIn_PYA = new DataGridView();
            dataGridViewOut_PYA = new DataGridView();
            openFileDialog_PYA = new OpenFileDialog();
            saveFileDialog_PYA = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_PYA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_PYA).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_PYA
            // 
            buttonOpenFile_PYA.Location = new Point(12, 376);
            buttonOpenFile_PYA.Name = "buttonOpenFile_PYA";
            buttonOpenFile_PYA.Size = new Size(218, 62);
            buttonOpenFile_PYA.TabIndex = 0;
            buttonOpenFile_PYA.Text = "Открыть файл";
            buttonOpenFile_PYA.UseVisualStyleBackColor = true;
            buttonOpenFile_PYA.Click += buttonOpenFile_PYA_Click;
            // 
            // buttonExecute_PYA
            // 
            buttonExecute_PYA.Location = new Point(273, 376);
            buttonExecute_PYA.Name = "buttonExecute_PYA";
            buttonExecute_PYA.Size = new Size(243, 62);
            buttonExecute_PYA.TabIndex = 1;
            buttonExecute_PYA.Text = "Выполнить";
            buttonExecute_PYA.UseVisualStyleBackColor = true;
            buttonExecute_PYA.Click += buttonExecute_PYA_Click;
            // 
            // buttonSaveFile_PYA
            // 
            buttonSaveFile_PYA.Location = new Point(571, 376);
            buttonSaveFile_PYA.Name = "buttonSaveFile_PYA";
            buttonSaveFile_PYA.Size = new Size(217, 62);
            buttonSaveFile_PYA.TabIndex = 2;
            buttonSaveFile_PYA.Text = "Сохранить результат";
            buttonSaveFile_PYA.UseVisualStyleBackColor = true;
            buttonSaveFile_PYA.Click += buttonSaveFile_PYA_Click;
            // 
            // labelIn_PYA
            // 
            labelIn_PYA.AutoSize = true;
            labelIn_PYA.Location = new Point(12, 28);
            labelIn_PYA.Name = "labelIn_PYA";
            labelIn_PYA.Size = new Size(140, 20);
            labelIn_PYA.TabIndex = 3;
            labelIn_PYA.Text = "Исходная матрица";
            // 
            // labelOut_PYA
            // 
            labelOut_PYA.AutoSize = true;
            labelOut_PYA.Location = new Point(461, 28);
            labelOut_PYA.Name = "labelOut_PYA";
            labelOut_PYA.Size = new Size(75, 20);
            labelOut_PYA.TabIndex = 4;
            labelOut_PYA.Text = "Результат";
            labelOut_PYA.Click += labelOut_PYA_Click;
            // 
            // dataGridViewIn_PYA
            // 
            dataGridViewIn_PYA.AllowUserToAddRows = false;
            dataGridViewIn_PYA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_PYA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_PYA.Location = new Point(12, 67);
            dataGridViewIn_PYA.Name = "dataGridViewIn_PYA";
            dataGridViewIn_PYA.ReadOnly = true;
            dataGridViewIn_PYA.RowHeadersVisible = false;
            dataGridViewIn_PYA.RowHeadersWidth = 51;
            dataGridViewIn_PYA.Size = new Size(335, 248);
            dataGridViewIn_PYA.TabIndex = 5;
            // 
            // dataGridViewOut_PYA
            // 
            dataGridViewOut_PYA.AllowUserToAddRows = false;
            dataGridViewOut_PYA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_PYA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_PYA.Location = new Point(461, 67);
            dataGridViewOut_PYA.Name = "dataGridViewOut_PYA";
            dataGridViewOut_PYA.ReadOnly = true;
            dataGridViewOut_PYA.RowHeadersVisible = false;
            dataGridViewOut_PYA.RowHeadersWidth = 51;
            dataGridViewOut_PYA.Size = new Size(327, 248);
            dataGridViewOut_PYA.TabIndex = 6;
            // 
            // openFileDialog_PYA
            // 
            openFileDialog_PYA.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewOut_PYA);
            Controls.Add(dataGridViewIn_PYA);
            Controls.Add(labelOut_PYA);
            Controls.Add(labelIn_PYA);
            Controls.Add(buttonSaveFile_PYA);
            Controls.Add(buttonExecute_PYA);
            Controls.Add(buttonOpenFile_PYA);
            Name = "FormMain";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_PYA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOpenFile_PYA;
        private Button buttonExecute_PYA;
        private Button buttonSaveFile_PYA;
        private Label labelIn_PYA;
        private Label labelOut_PYA;
        private DataGridView dataGridViewIn_PYA;
        private DataGridView dataGridViewOut_PYA;
        private OpenFileDialog openFileDialog_PYA;
        private SaveFileDialog saveFileDialog_PYA;
    }
}
