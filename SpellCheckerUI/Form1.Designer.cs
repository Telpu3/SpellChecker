namespace SpellCheckerUI
{
    partial class Form1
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
            rtbInput = new RichTextBox();
            btnCheck = new Button();
            btnAddWord = new Button();
            lblStats = new Label();
            rtbOutput = new RichTextBox();
            lstErrors = new ListBox();
            chkDamerau = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnExit = new Button();
            SuspendLayout();
            // 
            // rtbInput
            // 
            rtbInput.BackColor = Color.Silver;
            rtbInput.BorderStyle = BorderStyle.FixedSingle;
            rtbInput.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            rtbInput.Location = new Point(12, 148);
            rtbInput.Name = "rtbInput";
            rtbInput.Size = new Size(289, 163);
            rtbInput.TabIndex = 0;
            rtbInput.Text = "";
            // 
            // btnCheck
            // 
            btnCheck.BackColor = Color.DarkCyan;
            btnCheck.Cursor = Cursors.Hand;
            btnCheck.FlatStyle = FlatStyle.Popup;
            btnCheck.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCheck.ForeColor = Color.White;
            btnCheck.Location = new Point(38, 345);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(206, 35);
            btnCheck.TabIndex = 1;
            btnCheck.Text = "Проверить орфографию";
            btnCheck.UseVisualStyleBackColor = false;
            btnCheck.Click += btnCheck_Click;
            // 
            // btnAddWord
            // 
            btnAddWord.BackColor = Color.DarkCyan;
            btnAddWord.Cursor = Cursors.Hand;
            btnAddWord.FlatStyle = FlatStyle.Popup;
            btnAddWord.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddWord.ForeColor = Color.White;
            btnAddWord.Location = new Point(38, 404);
            btnAddWord.Name = "btnAddWord";
            btnAddWord.Size = new Size(204, 35);
            btnAddWord.TabIndex = 2;
            btnAddWord.Text = "Добавить в словарь";
            btnAddWord.UseVisualStyleBackColor = false;
            btnAddWord.Click += btnAddWord_Click;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblStats.ForeColor = Color.DimGray;
            lblStats.Location = new Point(357, 351);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(113, 23);
            lblStats.TabIndex = 3;
            lblStats.Text = "Статистика: ";
            lblStats.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // rtbOutput
            // 
            rtbOutput.BackColor = Color.Silver;
            rtbOutput.BorderStyle = BorderStyle.FixedSingle;
            rtbOutput.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            rtbOutput.Location = new Point(337, 148);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.ReadOnly = true;
            rtbOutput.Size = new Size(289, 163);
            rtbOutput.TabIndex = 4;
            rtbOutput.Text = "";
            // 
            // lstErrors
            // 
            lstErrors.BackColor = Color.Silver;
            lstErrors.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lstErrors.FormattingEnabled = true;
            lstErrors.Location = new Point(644, 148);
            lstErrors.Name = "lstErrors";
            lstErrors.Size = new Size(337, 165);
            lstErrors.TabIndex = 5;
            // 
            // chkDamerau
            // 
            chkDamerau.AutoSize = true;
            chkDamerau.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            chkDamerau.ForeColor = Color.DarkCyan;
            chkDamerau.Location = new Point(357, 419);
            chkDamerau.Name = "chkDamerau";
            chkDamerau.Size = new Size(408, 32);
            chkDamerau.TabIndex = 6;
            chkDamerau.Text = "Использовать Дамерау-Левенштейна";
            chkDamerau.UseVisualStyleBackColor = true;
            chkDamerau.CheckedChanged += chkDamerau_CheckedChanged;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.DarkCyan;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(981, 47);
            label1.TabIndex = 7;
            label1.Text = "Проверка орфографии";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(716, 96);
            label2.Name = "label2";
            label2.Size = new Size(214, 28);
            label2.TabIndex = 8;
            label2.Text = "Найденные ошибки:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(21, 96);
            label3.Name = "label3";
            label3.Size = new Size(296, 28);
            label3.TabIndex = 9;
            label3.Text = "Введите текст для проверки:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(420, 96);
            label4.Name = "label4";
            label4.Size = new Size(110, 28);
            label4.TabIndex = 10;
            label4.Text = "Результат:";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DarkCyan;
            btnExit.FlatStyle = FlatStyle.Popup;
            btnExit.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(85, 456);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(101, 40);
            btnExit.TabIndex = 11;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(981, 508);
            ControlBox = false;
            Controls.Add(btnExit);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(chkDamerau);
            Controls.Add(lstErrors);
            Controls.Add(rtbOutput);
            Controls.Add(lblStats);
            Controls.Add(btnAddWord);
            Controls.Add(btnCheck);
            Controls.Add(rtbInput);
            ForeColor = Color.DarkCyan;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "ПРОВЕРКА ОРФОГРАФИИ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbInput;
        private Button btnCheck;
        private Button btnAddWord;
        private Label lblStats;
        private RichTextBox rtbOutput;
        private ListBox lstErrors;
        private CheckBox chkDamerau;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnExit;
    }
}
