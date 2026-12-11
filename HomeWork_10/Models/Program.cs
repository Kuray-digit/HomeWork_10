using System;
using System.Collections.Generic;
using Program.Classes;

namespace Program.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EventManager manager = new EventManager();

            try
            {
                List<Student> students = manager.LoadStudents();

                Console.WriteLine("Список студентов:");

                foreach (Student student in students)
                {
                    Console.WriteLine(student);
                }

                Console.WriteLine("\nСоздание мероприятия");

                Console.Write("Введите название мероприятия: ");
                string eventName = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(eventName))
                {
                    Console.WriteLine("Название мероприятия не может быть пустым.");
                    return;
                }

                Console.Write("Введите необходимое количество участников: ");

                if (!int.TryParse(Console.ReadLine(), out int requiredParticipants))
                {
                    Console.WriteLine("Некорректное количество участников.");
                    return;
                }

                if (requiredParticipants <= 0 ||
                    requiredParticipants > students.Count)
                {
                    Console.WriteLine(
                        "Количество участников должно быть больше нуля " +
                        "и не превышать количество студентов."
                    );
                    return;
                }

                Event newEvent = new Event(eventName, requiredParticipants);

                List<Student> participants = manager.SelectParticipants(
                    students,
                    requiredParticipants
                );

                newEvent.AddParticipants(participants);

                string eventFile = manager.CreateEventFile(newEvent);

                manager.AppendParticipants(eventFile, participants);

                Console.WriteLine("\nВыбранные участники:");

                foreach (Student student in participants)
                {
                    Console.WriteLine(student);
                }

                Console.WriteLine("\nМероприятие успешно создано.");
                Console.WriteLine($"Файл мероприятия: {eventFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}