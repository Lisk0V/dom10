using BankAccountLibrary;

namespace test
{
    class Program
    {
        static void Main(string[] args)
        {
            string account1 = BankAccountFactory.CreateAccount(5);
            string account2 = BankAccountFactory.CreateAccount(34, AccountType.Текущий );
         
            BankAccount acc1 = BankAccountFactory.GetAccount(account1);
            BankAccount acc2 = BankAccountFactory.GetAccount(account2);

            bool closed = BankAccountFactory.CloseAccount(account1);
            Console.WriteLine($"Счет {account1} закрыт: {closed}");

        }
    }

}
