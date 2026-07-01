namespace Bank
{
    public partial class Form1 : Form
    {
        List<BankAccount> BankAccounts = new List<BankAccount>();

        public Form1()
        {
            InitializeComponent();

        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Ownertxt.Text))
                return;

            if (Interrestratenum.Value > 0)
            {
                SavingsAccount savingAccount = new SavingsAccount(Ownertxt.Text, Interrestratenum.Value);
                BankAccounts.Add(savingAccount);
            }
            else {

                BankAccount bankAccount = new BankAccount(Ownertxt.Text);
                BankAccounts.Add(bankAccount);
            }
         

            RefreshGrid();
            Ownertxt.Text = "";
            Interrestratenum.Value = 0;

        }
        private void RefreshGrid()
        {
            BanckAccountsGrid.DataSource = null;
            BanckAccountsGrid.DataSource = BankAccounts;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (BanckAccountsGrid.SelectedRows.Count == 1)
            {
                BankAccount SelectedBankAccount = BanckAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                string message = SelectedBankAccount.Deposit(AmountNum.Value);
                RefreshGrid();
                AmountNum.Value = 0;
                MessageBox.Show(message);

            }
        }

        private void WithdrawBtn_Click(object sender, EventArgs e)
        {
            if (BanckAccountsGrid.SelectedRows.Count == 1)
            {
                BankAccount SelectedBankAccount = BanckAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                string message = SelectedBankAccount.Withdraw(AmountNum.Value);
                RefreshGrid();
                AmountNum.Value = 0;

                MessageBox.Show(message);


            }
        }

      
    }
}
