using BankAccountLibrary;
using System.Collections;

namespace BankAccountLibrary
{
    public class BankAccountFactory
    {
        private static Hashtable ListAccounts = new Hashtable();

        public static string CreateAccount(decimal balance)
        {
            string id = GenerateAccountNumber();
            BankAccount account = new BankAccount(id, balance);
            ListAccounts[id] = account;
            return id;
        }

        public static string CreateAccount(decimal balance, AccountType accountType)
        {
            string id = GenerateAccountNumber();
            BankAccount account = new BankAccount(id, balance, accountType);
            ListAccounts[id] = account;
            return id;
        }

        public static bool CloseAccount(string accountNumber)
        {
            if (ListAccounts.ContainsKey(accountNumber))
            {
                ListAccounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        public static BankAccount GetAccount(string accountNumber)
        {
            return ListAccounts[accountNumber] as BankAccount;
        }
        private static string GenerateAccountNumber()
        {
            string guid = Guid.NewGuid().ToString();
            return guid;
        }
    }
}
