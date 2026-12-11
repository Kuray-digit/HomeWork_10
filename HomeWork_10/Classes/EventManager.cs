using System;
using System.Collections.Generic;

namespace Program.Classes
{
    public class EventManager
    {
        private List<Person> people;

        public EventManager()
        {
            people = new List<Person>
            {
                new Person(
                    "Анна",
                    Hobby.Anime,
                    "Ура! Наконец-то выходит новое аниме!"
                ),

                new Person(
                    "Иван",
                    Hobby.Games,
                    "Отлично! Пора готовиться к выходу новой игры!"
                ),

                new Person(
                    "Мария",
                    Hobby.Music,
                    "Замечательно! Нужно обязательно попасть на концерт!"
                ),

                new Person(
                    "Алексей",
                    Hobby.Sports,
                    "Прекрасно! С нетерпением жду соревнований!"
                ),

                new Person(
                    "Елена",
                    Hobby.Cinema,
                    "Здорово! Люблю смотреть новые фильмы!"
                )
            };
        }

        public void ShowPeople()
        {
            Console.WriteLine("Список людей и их увлечений:");

            foreach (Person person in people)
            {
                Console.WriteLine(person);
            }
        }

        public void ProcessEvent(Hobby selectedHobby)
        {
            bool found = false;

            Console.WriteLine("\nРеакции на событие:");

            foreach (Person person in people)
            {
                if (person.Hobby == selectedHobby)
                {
                    Console.WriteLine(
                        $"{person.Name}: {person.Reaction}"
                    );

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Никто не заинтересовался этим событием.");
            }
        }
    }
}