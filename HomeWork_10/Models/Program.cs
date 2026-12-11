
using Program.Classes;

namespace Program.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ComplexNumber a = new ComplexNumber(3, 4);
            ComplexNumber b = new ComplexNumber(2, 5);

            Console.WriteLine("Исходные комплексные числа:");
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");

            Console.WriteLine("\nАрифметические операции:");

            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");

            Console.WriteLine("\nПроверка равенства:");

            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");

            Console.WriteLine("\nПроверка Equals:");

            Console.WriteLine($"a.Equals(b): {a.Equals(b)}");

            ComplexNumber c = new ComplexNumber(3, 4);

            Console.WriteLine($"a.Equals(c): {a.Equals(c)}");
            Console.WriteLine($"a == c: {a == c}");

            Console.ReadKey();
        }
    }
}
