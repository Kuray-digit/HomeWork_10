
using System;
using HomeWork_6.Classes;

namespace HomeWork_6.Models
{
    class Program
    {
        static void Main(string[] args)
        {
            Building building1 = Creator.CreateBuild(
                30.0, 10, 100, 4
            );

            Building building2 = Creator.CreateBuild(
                15.5, 5, 40, 2
            );

            Building building3 = Creator.CreateBuild(
                20.0, 8, 64
            );

            building1.PrintInfo();
            building2.PrintInfo();
            building3.PrintInfo();

            Building? foundBuilding = Creator.GetBuild(
                building2.BuildingNumber
            );

            if (foundBuilding != null)
            {
                Console.WriteLine("Здание найдено:");
                foundBuilding.PrintInfo();
            }
            else
            {
                Console.WriteLine("Здание не найдено.");
            }

            bool deleted = Creator.DeleteBuild(
                building2.BuildingNumber
            );

            if (deleted)
            {
                Console.WriteLine(
                    $"Здание №{building2.BuildingNumber} успешно удалено."
                );
            }
            else
            {
                Console.WriteLine("Не удалось удалить здание.");
            }

            foundBuilding = Creator.GetBuild(
                building2.BuildingNumber
            );

            if (foundBuilding != null)
            {
                Console.WriteLine("Здание найдено.");
            }
            else
            {
                Console.WriteLine("Здание отсутствует в хеш-таблице.");
            }

            Building? first = Creator.GetBuild(
                building1.BuildingNumber
            );

            Building? third = Creator.GetBuild(
                building3.BuildingNumber
            );

            Console.WriteLine(
                $"Первое здание: {(first != null ? "найдено" : "не найдено")}"
            );

            Console.WriteLine(
                $"Третье здание: {(third != null ? "найдено" : "не найдено")}"
            );

            Console.ReadLine();
        }
    }
}
