using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountAssessment
{
    public class BankAccountSystem
    {
        public string AccountName { get; private set; }
        public decimal Balance { get; private set; }

        public BankAccountSystem(string name, decimal balance)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Bank Account must have a name can not be left blank.");
            }
            else if (decimal.IsNegative(balance))
            {
                throw new ArgumentOutOfRangeException("Balance can not be a negative number");
            }
            AccountName = name;
            Balance = balance;
        }

        public bool Deposit(decimal deposit)
        {
            if (deposit <= 0)
            {
                return false;
            }
            
                Balance = Balance + deposit;
            return true;
        }

        public bool Withdraw(decimal withdraw)
        {
            if (withdraw <= 0 || withdraw > Balance)
            {
                return false;
            }
             Balance = Balance - withdraw;
            return true;
        }

        public bool Transfer(BankAccountSystem? recipient, decimal amount )
        {
            if(recipient is null)
            {
                return false;
            }
            if(ReferenceEquals(this, recipient))
            {
                return false;
            }
            if(!Withdraw(amount))
            {
                return false;
            }
            recipient.Deposit(amount);
            return true;
        }
    }
}
