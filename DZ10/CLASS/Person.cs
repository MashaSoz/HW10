using System;
using System.Collections.Generic;
using System.Linq;
namespace DZ10.CLASS
{
    public class Person
    {
        public string Name { get; set; }
        public List<string> Hobbies { get; set; }

        public Person(string name, List<string> hobbies)
        {
            Name = name;
            Hobbies = hobbies;
        }

        public void ReactToEvent(string eventName)
        {
            string[] reactions = {
            $"Ура! {eventName} - ждал этого!",
            $"Отлично! {eventName} - обязательно пойду!",
            $"Наконец-то {eventName}! Не пропущу!",
            $"Супер! {eventName} - то, что нужно!",
            $"Отлично! {eventName} - жду с нетерпением!",
            $"Здорово! {eventName} - обязательно посмотрю!",
            $"Класс! {eventName} - буду там!"
        };

            Random random = new Random();
            Console.WriteLine($"{Name}: {reactions[random.Next(reactions.Length)]}");
        }

        public bool IsInterestedIn(string eventName)
        {
            return Hobbies.Any(hobby => eventName.ToLower().Contains(hobby.ToLower()));
        }

        public string GetInfo()
        {
            return $"{Name} увлекается: {string.Join(", ", Hobbies)}";
        }
    }
}
