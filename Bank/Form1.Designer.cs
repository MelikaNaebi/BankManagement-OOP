namespace Bank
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
            label1 = new Label();
            label2 = new Label();
            Ownertxt = new TextBox();
            AmountNum = new NumericUpDown();
            BanckAccountsGrid = new DataGridView();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            CreateAccountBtn = new Button();
            label3 = new Label();
            Interrestratenum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BanckAccountsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Interrestratenum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(35, 44);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 0;
            label1.Text = "Owner";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(19, 281);
            label2.Name = "label2";
            label2.Size = new Size(100, 32);
            label2.TabIndex = 1;
            label2.Text = "Amount";
            // 
            // Ownertxt
            // 
            Ownertxt.Location = new Point(145, 50);
            Ownertxt.Name = "Ownertxt";
            Ownertxt.Size = new Size(171, 27);
            Ownertxt.TabIndex = 2;
            //Ownertxt.TextChanged += Ownertxt_TextChanged;
            // 
            // AmountNum
            // 
            AmountNum.Location = new Point(145, 281);
            AmountNum.Maximum = new decimal(new int[] { 1215752191, 23, 0, 0 });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(171, 27);
            AmountNum.TabIndex = 3;
            // 
            // BanckAccountsGrid
            // 
            BanckAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BanckAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BanckAccountsGrid.Location = new Point(359, 59);
            BanckAccountsGrid.Name = "BanckAccountsGrid";
            BanckAccountsGrid.RowHeadersWidth = 51;
            BanckAccountsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BanckAccountsGrid.Size = new Size(413, 207);
            BanckAccountsGrid.TabIndex = 4;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(359, 272);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(200, 56);
            DepositBtn.TabIndex = 5;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(565, 272);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(207, 56);
            WithdrawBtn.TabIndex = 6;
            WithdrawBtn.Text = "withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(123, 160);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(207, 56);
            CreateAccountBtn.TabIndex = 7;
            CreateAccountBtn.Text = "CreateAccount";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(7, 96);
            label3.Name = "label3";
            label3.Size = new Size(132, 23);
            label3.TabIndex = 9;
            label3.Text = "Interest rate (%)";
            // 
            // Interrestratenum
            // 
            Interrestratenum.Location = new Point(154, 96);
            Interrestratenum.Name = "Interrestratenum";
            Interrestratenum.Size = new Size(150, 27);
            Interrestratenum.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 423);
            Controls.Add(Interrestratenum);
            Controls.Add(label3);
            Controls.Add(CreateAccountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(BanckAccountsGrid);
            Controls.Add(AmountNum);
            Controls.Add(Ownertxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BanckAccountsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)Interrestratenum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox Ownertxt;
        private NumericUpDown AmountNum;
        private DataGridView BanckAccountsGrid;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private Button CreateAccountBtn;
        private Label label3;
        private NumericUpDown Interrestratenum;
    }
}
