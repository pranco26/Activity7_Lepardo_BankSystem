using Microsoft.VisualBasic;

namespace Activity7_Lepardo_BankSystem
{
    public partial class Form1 : Form
    {
        BankAccount userAccount = new BankAccount(1000);

        BankAccount anotherAccount = new BankAccount(500);
        public Form1()
        {
            InitializeComponent();
            bal.Text = $"Balance: {userAccount.Balance:C}";
            anotheracc.Text = $"Another Account Balance: {anotherAccount.Balance:C}";

            txtamount.KeyPress += amount_KeyPress;
        }
        private void amount_KeyPress(object sender, KeyPressEventArgs e)

        {


            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void amount_TextChanged(object sender, EventArgs e)
        {

        }

        private void submit_Click(object sender, EventArgs e)
        {
            if (userAccount.IsLocked)
            {
                MessageBox.Show("Account locked due to 3 incorrect PIN attempts.");
                return;
            }


            string enteredPin = Interaction.InputBox("Enter your PIN:", "PIN Verification", "");

            if (!userAccount.ValidatePin(enteredPin))
            {
                int attemptsLeft = 3 - userAccount.WrongAttempts;
                MessageBox.Show($"Incorrect PIN. Attempts left before lock: {attemptsLeft}");
                return;
            }


            decimal amount = 0;
            decimal.TryParse(txtamount.Text, out amount);


            if (deposit.Checked)

            {

                userAccount.Deposit(amount);

            }

            else if (withdraw.Checked)

            {

                if (!userAccount.Withdraw(amount))

                    MessageBox.Show("Insufficient funds.");

            }

            else if (transfer.Checked)
            {
                if (!userAccount.Transfer(anotherAccount, amount))
                    MessageBox.Show("Transfer failed. Insufficient funds.");
                anotheracc.Text = $"Another Account Balance: {anotherAccount.Balance:C}";
            }

            else if (checkbal.Checked)

            {

                MessageBox.Show($"Current Balance: {userAccount.Balance:C}");

            }


            bal.Text = $"Balance: {userAccount.Balance:C}";

            txtamount.Clear();
        }
    }
}
        
