using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity7_Lepardo_BankSystem
{
    internal class Class1
    {
    }
    public class BankAccount

    {

        private decimal balance;
        private string pin = "1234";
        private int _wrongAttempts = 0;

        public bool IsLocked { get; private set; } = false;


        public BankAccount(decimal initialBalance)

        {

            balance = initialBalance;

        }


        public decimal Balance => balance;
        public int WrongAttempts => _wrongAttempts;


        public void Deposit(decimal amount)

        {

            if (amount > 0)

                balance += amount;

        }
        public bool ValidatePin(string enteredPin)
        {
            if (IsLocked)
                return false;

            if (enteredPin == pin)
            {
                _wrongAttempts = 0;
                return true;
            }

            _wrongAttempts++;

            if (_wrongAttempts >= 3)
                IsLocked = true;

            return false;
        }


        public bool Withdraw(decimal amount)

        {

            if (amount > 0 && amount <= balance)

            {

                balance -= amount;

                return true;

            }

            return false;

        }


        public bool Transfer(BankAccount targetAccount, decimal amount)
        {
            if (Withdraw(amount))
            {
                targetAccount.Deposit(amount);
                return true;
            }
            return false;
        }

    }
}

