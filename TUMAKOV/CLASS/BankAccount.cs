using System;
namespace TUMAKOV.CLASS
{
    public class BankAccount
    {
        private string accountNum;
        private decimal balance;
        private BancTypesEnum.BancTypeEn accType;
        private static int accCount = 0;

        private static string GenAccNum()
        {
            accCount++;
            return $"ACC{accCount:D8}";
        }

        internal BankAccount()
        {
            accountNum = GenAccNum();
        }

        public void SetBalance(decimal balance)
        {
            this.balance = balance;
        }

        public void SetAccType(BancTypesEnum.BancTypeEn accountType)
        {
            accType = accountType;
        }

        public string GetAccNum()
        {
            return accountNum;
        }

        public decimal GetBalance()
        {
            return balance;
        }

        public BancTypesEnum.BancTypeEn GetAccType()
        {
            return accType;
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
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }
        public bool TransferMoney(BankAccount fromAccount, decimal amount)
        {
            if (fromAccount == null || amount <= 0)
                return false;

            bool withdrawalSuccess = fromAccount.Withdraw(amount);
            if (withdrawalSuccess)
            {
                this.Deposit(amount);
                return true;
            }
            return false;
        }
        public void PrintAcc()
        {
            Console.WriteLine($"Номер счета: {accountNum}");
            Console.WriteLine($"Баланс: {balance}");
            Console.WriteLine($"Тип счета: {accType}");
        }
        public void DemoOp()
        {
            PrintAcc();
            Console.WriteLine();

            Deposit(5000.25m);
            Console.WriteLine("После пополнения на 5000.25:");
            PrintAcc();
            Console.WriteLine();

            bool success = Withdraw(3000.50m);
            Console.WriteLine($"Попытка снять 3000.50: {(success ? "Успешно" : "Недостаточно средств")}");
            PrintAcc();
            Console.WriteLine();

            bool success2 = Withdraw(50000.00m);
            Console.WriteLine($"Попытка снять 50000.00: {(success2 ? "Успешно" : "Недостаточно средств")}");
            PrintAcc();
        }
    }
}
