using BankAccount.Enums;
namespace BankOverride

{
    internal class BankOverride
    {
        public string Id { get; }
        public decimal Balance { get; private set; }

        private AccountType AccountType;



        public BankOverride(string id, decimal balance)
        {
            Id = id;
            Balance = balance;
            AccountType = AccountType.Текущий;

        }

        public BankOverride(string id, decimal balance, AccountType accountType)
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

        public static bool operator ==(BankOverride account1, BankOverride account2)
        {
            if (ReferenceEquals(account1, account2))
                return true;

            if (account1 is null || account2 is null)
                return false;

            return account1.Id == account2.Id && account1.AccountType == account2.AccountType && account1.Balance == account2.Balance;
        }

        
        public static bool operator !=(BankOverride account1, BankOverride account2)
        {
            return !(account1 == account2);
        }

        
        public override bool Equals(object obj)
        {
            if (obj is BankOverride otherAccount)
            {
                return this == otherAccount;
            }
            return false;
        }

       
        public override int GetHashCode()
        {
            return (Id +  Balance).GetHashCode();
        }

        
        public override string ToString()
        {
            return $"Счет: {Id}, Баланс: {Balance}";
        }

    }
}