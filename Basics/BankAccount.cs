using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.Basics
{
    public class BankAccount
    {
        // Private Fields
        private readonly string _accountNumber;
        private decimal _balance;
        private string _accountHolderName;

        // Constructor
        public BankAccount(string accountNumber, decimal balance, string accountHolderName)
        {
            _accountNumber = accountNumber;
            _accountHolderName = accountHolderName;
            _balance = balance;
        }

        // Public readonly properties
        public string AccountNumber => _accountNumber;
        public string AccountHolderName
        {
            get => _accountHolderName;
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Accounholder name cannot be empty");
                }
                _accountHolderName = value;
            }
        }
        public decimal Balance => _balance;

        public void Debit(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Debit amount should be positive");
            }
            if (amount > _balance)
            {
                throw new ArgumentException("Debit amount should not be greater than balance");
            }

            _balance -= amount;
            Console.WriteLine($"Amount {amount} debited from Account {_accountNumber} and new balance is {_balance}");
        }

        public void Credit(int amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentException("Credit amount should be positive");
            }
            _balance += amount;
            Console.WriteLine($"Amount {amount} credited to account {_accountNumber} and new balance is {_balance}");
        }

        public void DisplayBalance()
        {
            Console.WriteLine($"Account Number {_accountNumber}, Account Holder Name {_accountHolderName}, Balance {_balance}");
        }
    }
}
