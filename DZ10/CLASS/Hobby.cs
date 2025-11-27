using System;
using System.Collections.Generic;
namespace DZ10.CLASS
{
    public class Hobby
    {
        private List<Person> people;
        private List<string> events;

        public Hobby()
        {
            people = new List<Person>
        {
            new Person("Мария", new List<string> {"кино", "мультфильм", "сериал"}),
            new Person("Артем", new List<string> {"театр", "выставка", "мода"}),
            new Person("София", new List<string> {"музыка", "игра на гитаре", "концерт"}),
            new Person("Максим", new List<string> {"коллекционирование кукол", "рисование", "танцы"})
        };

            events = new List<string>
        {
            "Выход нового сериала",
            "Концерт рок-группы",
            "Выставка современного искусства",
            "Премьера фильма",
            "Кинофестиваль",
            "Театральная премьера",
            "Модный показ",
            "Музыкальный фестиваль",
            "Выставка кукол"
        };
        }

        public void ShowMenu()
        {
            Console.WriteLine("СЛЕЖЕНИЕ ЗА ИНТЕРЕСНЫМИ СОБЫТИЯМИ:");
            Console.WriteLine("\n1. Выбрать событие из списка");
            Console.WriteLine("2. Ввести свое событие");
            Console.WriteLine("3. Показать всех людей и их увлечения");
            Console.WriteLine("4. Выход");
            Console.Write("\nВыберите действие (1-4): ");
        }

        public void ShowEventsAndReact()
        {
            Console.WriteLine("\nДОСТУПНЫЕ СОБЫТИЯ:");
            for (int i = 0; i < events.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {events[i]}");
            }

            Console.Write($"\nВыберите номер события (1-{events.Count}): ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= events.Count)
            {
                string selectedEvent = events[choice - 1];
                ProcessEvent(selectedEvent);
            }
            else
            {
                Console.WriteLine("Неверный номер события!");
            }
        }

        public void EnterCustomEvent()
        {
            Console.Write("\nВведите свое событие: ");
            string customEvent = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(customEvent))
            {
                ProcessEvent(customEvent);

                if (!events.Contains(customEvent))
                {
                    events.Add(customEvent);
                    Console.WriteLine($"Событие добавлено в список под номером {events.Count}");
                }
            }
            else
            {
                Console.WriteLine("Событие не может быть пустым!");
            }
        }

        public void ProcessEvent(string eventName)
        {
            Console.WriteLine($"\nРЕАКЦИИ НА СОБЫТИЕ: {eventName}:");

            bool foundReaction = false;
            foreach (var person in people)
            {
                if (person.IsInterestedIn(eventName))
                {
                    person.ReactToEvent(eventName);
                    foundReaction = true;
                }
            }

            if (!foundReaction)
            {
                Console.WriteLine("Никто не проявил интереса");
            }
        }

        public void ShowPeopleInfo()
        {
            Console.WriteLine("\nКОМАНДА И ИХ УВЛЕЧЕНИЯ:");
            foreach (var person in people)
            {
                Console.WriteLine(person.GetInfo());
            }
        }
    }
}
