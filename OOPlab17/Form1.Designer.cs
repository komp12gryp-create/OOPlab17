namespace OOPlab17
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
            lblTitle = new Label();
            lblAmount = new Label();
            lblCurrency = new Label();
            txtAmount = new TextBox();
            cmbCurrency = new ComboBox();
            btnConvert = new Button();
            btnClear = new Button();
            lblResult = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(120, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(310, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Конвертер валют у рублі";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 10F);
            lblAmount.Location = new Point(20, 35);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(53, 23);
            lblAmount.TabIndex = 1;
            lblAmount.Text = "Сума:";
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Font = new Font("Segoe UI", 10F);
            lblCurrency.Location = new Point(20, 75);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(69, 23);
            lblCurrency.TabIndex = 2;
            lblCurrency.Text = "Валюта:";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 10F);
            txtAmount.Location = new Point(130, 32);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(340, 30);
            txtAmount.TabIndex = 3;
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Font = new Font("Segoe UI", 10F);
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Items.AddRange(new object[] {
            "Долар (USD)",
            "Євро (EUR)"});
            cmbCurrency.Location = new Point(130, 72);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(340, 31);
            cmbCurrency.TabIndex = 4;
            // 
            // btnConvert
            // 
            btnConvert.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConvert.Location = new Point(130, 120);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(160, 40);
            btnConvert.TabIndex = 5;
            btnConvert.Text = "Конвертувати";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Location = new Point(310, 120);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 40);
            btnClear.TabIndex = 6;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 11F);
            lblResult.ForeColor = Color.DarkGreen;
            lblResult.Location = new Point(20, 30);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(460, 60);
            lblResult.TabIndex = 7;
            lblResult.Text = "";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblAmount);
            groupBox1.Controls.Add(lblCurrency);
            groupBox1.Controls.Add(txtAmount);
            groupBox1.Controls.Add(cmbCurrency);
            groupBox1.Controls.Add(btnConvert);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Font = new Font("Segoe UI", 10F);
            groupBox1.Location = new Point(25, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(500, 180);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Введення даних";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblResult);
            groupBox2.Font = new Font("Segoe UI", 10F);
            groupBox2.Location = new Point(25, 255);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(500, 110);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Результат";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(552, 385);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Конвертер валют";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblAmount;
        private Label lblCurrency;
        private TextBox txtAmount;
        private ComboBox cmbCurrency;
        private Button btnConvert;
        private Button btnClear;
        private Label lblResult;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}
