using System;
using TUMAKOV.CLASS;
using TUMAKOV.DELEGATES;
namespace TUMAKOV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("дз11.1\n");
            Console.WriteLine("1. Создание счетов:");
            BankAccount account1 = Creator.CreateBuild(1000m, BancTypesEnum.BancTypeEn.Текущий);
            BankAccount account2 = Creator.CreateBuild(5000m, BancTypesEnum.BancTypeEn.Сберегательный);
            BankAccount account3 = Creator.CreateBuild(BancTypesEnum.BancTypeEn.Кредитный);
            BankAccount account4 = Creator.CreateBuild();
            Console.WriteLine("\n2. Информация о всех счетах:");
            Creator.PrintAllAccounts();
            Console.WriteLine("\n3. Тестирование операций:");
            account1.Deposit(500m);
            Console.WriteLine($"Пополнение счета {account1.GetAccNum()} на 500");
            Console.WriteLine($"Баланс: {account1.GetBalance()}");
            bool success = account2.Withdraw(1000m);
            Console.WriteLine($"Снятие со счета {account2.GetAccNum()} 1000: {(success ? "Успешно" : "Неудача")}");
            Console.WriteLine($"Баланс: {account2.GetBalance()}");
            Console.WriteLine("\n4. Удаление счета:");
            string accNumberToRemove = account3.GetAccNum();
            Creator.RemoveAccount(accNumberToRemove);
            Console.WriteLine("\n5. Информация о счетах после удаления:");
            Creator.PrintAllAccounts();
            Console.WriteLine("\n6. Попытка удаления несуществующего счета:");
            Creator.RemoveAccount("NON_EXISTENT");


            Console.WriteLine("дз11.1\n");
            Rational r1 = new Rational(3, 5);
            Rational r2 = new Rational(2, 7);
            Rational r3 = new Rational(6, 10);
            Console.WriteLine($"r1 = {r1}"); 
            Console.WriteLine($"r2 = {r2}"); 
            Console.WriteLine($"r3 = {r3}"); 
            Console.WriteLine($"r1 == r3: {r1 == r3}"); 
            Console.WriteLine($"r1 != r2: {r1 != r2}"); 
            Console.WriteLine($"r1 < r2: {r1 < r2}");   
            Console.WriteLine($"r1 > r2: {r1 > r2}");  
            Console.WriteLine($"r1 + r2 = {r1 + r2}"); 
            Console.WriteLine($"r2 - r1 = {r2 - r1}"); 
            Console.WriteLine($"r1 * r2 = {r1 * r2}"); 
            Console.WriteLine($"r2 / r1 = {r2 / r1}"); 
            Console.WriteLine($"r2 % r1 = {r2 % r1}"); 
            Rational r4 = new Rational(4, 9);
            Console.WriteLine($"r4++ = {r4++}");
            Console.WriteLine($"После инкремента: {r4}");
            Console.WriteLine($"r4-- = {r4--}"); 
            Console.WriteLine($"После декремента: {r4}");
            float f = (float)r1;
            Console.WriteLine($"r1 как float: {f}"); 
            int i = (int)r1;
            Console.WriteLine($"r1 как int: {i}"); 
            Rational r5 = 8; 
            Console.WriteLine($"r5 = {r5}"); 
            Console.WriteLine($"r1.Equals(r3): {r1.Equals(r3)}"); 
            Rational r6 = new Rational(15, 25); 
            Console.WriteLine($"r6 = {r6}"); 
            Console.WriteLine($"r1 == r6: {r1 == r6}");
            Console.WriteLine("дз11.1\n");
            ComplexNumber a = new ComplexNumber(3, 2);
            ComplexNumber b = new ComplexNumber(1, -4);
            Console.WriteLine("Комплексное число a: " + a);
            Console.WriteLine("Комплексное число b: " + b);
            Console.WriteLine();
            ComplexNumber sum = a + b;
            Console.WriteLine($"Сложение: {a} + {b} = {sum}");
            ComplexNumber difference = a - b;
            Console.WriteLine($"Вычитание: {a} - {b} = {difference}");
            ComplexNumber product = a * b;
            Console.WriteLine($"Умножение: {a} * {b} = {product}");
            Console.WriteLine($"a == b: {a == b}");
            ComplexNumber c = new ComplexNumber(3, 2);
            Console.WriteLine($"a == c: {a == c} (c = {c})");
            Console.WriteLine("\nДополнительные примеры:");
            ComplexNumber d = new ComplexNumber(0, 1);
            ComplexNumber e = new ComplexNumber(2, 0);
            Console.WriteLine($"d = {d}");
            Console.WriteLine($"e = {e}");
            Console.WriteLine($"d + e = {d + e}");
            Console.WriteLine($"d * e = {d * e}");


            Console.WriteLine("дз11.1\n");
            Book[] bookArray = new Book[]
        {
            new Book("Книжный вор", "Маркус Зусак", "Эксмо"),
            new Book("Белые ночи", "Федор Достоевский", "Магистраль"),
            new Book("Три товарища", "Эрих Мария Ремарк", "АСТ"),
            new Book("Повелитель мух", "Уильям Голдинг", "Триумф")
        };

            BookContainer container = new BookContainer(bookArray);

            Console.WriteLine("Исходный список книг:");
            container.PrintBooks();

            BookComparison sortByTitle = BookComparers.CompareByTitle;
            container.SortBooks(sortByTitle);
            Console.WriteLine("После сортировки по названию:");
            container.PrintBooks();

            BookComparison sortByAuthor = BookComparers.CompareByAuthor;
            container.SortBooks(sortByAuthor);
            Console.WriteLine("После сортировки по автору:");
            container.PrintBooks();

            BookComparison sortByPublisher = BookComparers.CompareByPublisher;
            container.SortBooks(sortByPublisher);
            Console.WriteLine("После сортировки по издательству:");
            container.PrintBooks();

            Console.ReadLine();
        }
    }
}
