
using Program.Classes;

namespace Program.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RationalNumber a = new RationalNumber(1, 2);
            RationalNumber b = new RationalNumber(3, 4);

            Console.WriteLine("Исходные дроби:");
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");

            Console.WriteLine("\nАрифметические операции:");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");
            Console.WriteLine($"a % b = {a % b}");

            Console.WriteLine("\nОператоры сравнения:");
            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a < b: {a < b}");
            Console.WriteLine($"a > b: {a > b}");
            Console.WriteLine($"a <= b: {a <= b}");
            Console.WriteLine($"a >= b: {a >= b}");

            Console.WriteLine("\nМетод Equals:");
            Console.WriteLine(a.Equals(b));

            Console.WriteLine("\nИнкремент и декремент:");
            RationalNumber c = new RationalNumber(1, 2);

            Console.WriteLine($"c = {c}");
            Console.WriteLine($"c++ = {++c}");
            Console.WriteLine($"c-- = {--c}");

            Console.WriteLine("\nПреобразование типов:");

            RationalNumber fromInt = 5;
            Console.WriteLine($"int -> RationalNumber: {fromInt}");

            RationalNumber fromFloat = (RationalNumber)0.75f;
            Console.WriteLine($"float -> RationalNumber: {fromFloat}");

            int intValue = (int)b;
            Console.WriteLine($"RationalNumber -> int: {intValue}");

            float floatValue = b;
            Console.WriteLine($"RationalNumber -> float: {floatValue}");

            Console.WriteLine("\nСокращение дроби:");

            RationalNumber d = new RationalNumber(6, 8);
            Console.WriteLine($"6/8 = {d}");

            Console.ReadKey();
        }
    }
}
