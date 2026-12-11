using System.Collections;
using System.Collections.Generic;
using Program.Models;

namespace Program.Classes
{
    public class BankAccountFactory
    {
        private readonly Hashtable accounts = new Hashtable();

        public string CreateAccount()
        {
            BankAccount account = new BankAccount();

            accounts.Add(account.AccountNumber, account);

            return account.AccountNumber;
        }

        public string CreateAccount(decimal initialBalance)
        {
            BankAccount account = new BankAccount(initialBalance);

            accounts.Add(account.AccountNumber, account);

            return account.AccountNumber;
        }

        public string CreateAccount(BankCards type)
        {
            BankAccount account = new BankAccount(type);

            accounts.Add(account.AccountNumber, account);

            return account.AccountNumber;
        }

        public string CreateAccount(decimal initialBalance, BankCards type)
        {
            BankAccount account = new BankAccount(initialBalance, type);

            accounts.Add(account.AccountNumber, account);

            return account.AccountNumber;
        }

        public BankAccount GetAccount(string accountNumber)
        {
            return accounts[accountNumber] as BankAccount;
        }

        public List<BankAccount> GetAllAccounts()
        {
            List<BankAccount> result = new List<BankAccount>();

            foreach (BankAccount account in accounts.Values)
            {
                result.Add(account);
            }

            return result;
        }

        public bool CloseAccount(string accountNumber)
        {
            BankAccount account = GetAccount(accountNumber);

            if (account == null)
            {
                return false;
            }

            account.Dispose();

            accounts.Remove(accountNumber);

            return true;
        }
    }
}
