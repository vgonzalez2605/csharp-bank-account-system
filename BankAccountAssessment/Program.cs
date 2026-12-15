using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountAssessment
{
    internal class Program
    {

        static void Main(string[] args)
        {
            BankAccountSystem account1 = new BankAccountSystem("Victor", 500.00m);
            BankAccountSystem account2 = new BankAccountSystem("Celina", 100m);

            Success(account1.Deposit(50m));
            DisplayAccount(account1);

            Success(account1.Withdraw(50m));
            DisplayAccount(account1);
            DisplayAccount(account2);

            Success(account1.Transfer(account2, 100));
            DisplayAccount(account1);
            DisplayAccount(account2);
            

        }


        public static void Success(bool transaction)
        {
            if (transaction)
            {
                Console.WriteLine("Transaction was a success!");
            }
            else { Console.WriteLine("Transaction unsuccessful."); }

            
        }
        public static void DisplayAccount(BankAccountSystem account)
        {
            string name = account.AccountName;
            decimal balance = account.Balance;

            Console.WriteLine($"{name} : {balance}");
        }
    }
}