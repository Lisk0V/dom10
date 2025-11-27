using BankAccountLibrary;
using System.Security.Cryptography;

namespace BankAccountLibrary
{
    public class BankAccount
    {
        public string Id { get; }
        public decimal Balance { get; private set; }
        
        private AccountType AccountType;

       

        public BankAccount(string id ,decimal balance)
        {
            Id = id;
            Balance = balance;
            AccountType = AccountType.Текущий;
            
        }

        public BankAccount(string id, decimal balance, AccountType accountType)
        {
            Id = id;
            Balance = balance;
            AccountType = accountType;
            
        }

        public void DecreaseMoney(decimal money)
        {
            if (money < 0)
            {
                throw new ArgumentException("Сумма не может быть отрицательной!\n");
            }
            else if (money == 0)
            {
                throw new ArgumentException("Введенная сумма не может быть равна 0\n");
            }

            if (Balance >= money)
            {
                Balance -= money;
                

                Console.WriteLine($"Сумма {money} успешно выведена!\nТекущий баланс: {Balance}\n");
            }
            else
            {
                Console.WriteLine("На балансе недостаточно средств!\n");
            }
        }
        public void IncreaseBalance(decimal money)
        {
            if (money <= 0)
            {
                throw new ArgumentException("Сумма пополнения не может быть отрицательной!\n");
            }

            Balance += money;            
            Console.WriteLine($"Баланс успешно пополнен на {money}\nТекущий баланс: {Balance}\n");
        }



    }
}
