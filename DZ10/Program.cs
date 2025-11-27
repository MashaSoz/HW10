using DZ10.CLASS;
using System;
namespace DZ10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("№2");
            Hobby hobby = new Hobby();
            hobby.ShowMenu();
            string menuChoice = Console.ReadLine();
            switch (menuChoice)
            {
                case "1":
                    hobby.ShowEventsAndReact();
                    break;

                case "2":
                    hobby.EnterCustomEvent();
                    break;

                case "3":
                    hobby.ShowPeopleInfo();
                    break;

                case "4":
                    Console.WriteLine("До свидания!");
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
}
