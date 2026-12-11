using System;
using Program.Classes;

namespace Program.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EventManager manager = new EventManager();

            manager.ShowPeople();

            Console.WriteLine("\nВыберите событие:");
            Console.WriteLine("1. Выход нового аниме");
            Console.WriteLine("2. Выход новой видеоигры");
            Console.WriteLine("3. Музыкальный концерт");
            Console.WriteLine("4. Спортивные соревнования");
            Console.WriteLine("5. Выход нового фильма");

            Console.Write("\nВведите номер события: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Некорректный ввод.");
                return;
            }

            Hobby selectedHobby;

            switch (choice)
            {
                case 1:
                    selectedHobby = Hobby.Anime;
                    break;

                case 2:
                    selectedHobby = Hobby.Games;
                    break;

                case 3:
                    selectedHobby = Hobby.Music;
                    break;

                case 4:
                    selectedHobby = Hobby.Sports;
                    break;

                case 5:
                    selectedHobby = Hobby.Cinema;
                    break;

                default:
                    Console.WriteLine("Такого события нет в списке.");
                    return;
            }

            manager.ProcessEvent(selectedHobby);

            Console.ReadKey();
        }
    }
}