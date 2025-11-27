using System;
using System.Collections;
namespace TUMAKOV.CLASS
{
    public class Creator
    {
        private static Hashtable accountsTable = new Hashtable();

        private Creator() { }

        public static BankAccount CreateBuild(decimal initialBalance, BancTypesEnum.BancTypeEn accountType)
        {
            BankAccount account = new BankAccount();
            account.SetBalance(initialBalance);
            account.SetAccType(accountType);

            accountsTable[account.GetAccNum()] = account;
            Console.WriteLine($"Создан счет: {account.GetAccNum()}");

            return account;
        }

        public static BankAccount CreateBuild(BancTypesEnum.BancTypeEn accountType)
        {
            return CreateBuild(0, accountType);
        }

        public static BankAccount CreateBuild()
        {
            return CreateBuild(0, BancTypesEnum.BancTypeEn.Текущий);
        }

        public static bool RemoveAccount(string accountNumber)
        {
            if (accountsTable.ContainsKey(accountNumber))
            {
                accountsTable.Remove(accountNumber);
                Console.WriteLine($"Счет {accountNumber} удален из хранилища");
                return true;
            }
            else
            {
                Console.WriteLine($"Счет {accountNumber} не найден");
                return false;
            }
        }

        public static void PrintAllAccounts()
        {
            Console.WriteLine("\n=== ВСЕ СОЗДАННЫЕ СЧЕТА ===");
            if (accountsTable.Count == 0)
            {
                Console.WriteLine("Счетов нет");
                return;
            }

            foreach (DictionaryEntry entry in accountsTable)
            {
                BankAccount account = (BankAccount)entry.Value;
                account.PrintAcc();
                Console.WriteLine("---");
            }
            Console.WriteLine($"Всего счетов: {accountsTable.Count}");
        }
    }
}
