using Program.Interfaces;

namespace Program.Classes
{
    public class RationalNumber : IRationalNumber
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public RationalNumber(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть равен нулю.");

            Numerator = numerator;
            Denominator = denominator;

            Normalize();
        }

        private void Normalize()
        {
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }

            int gcd = GCD(Math.Abs(Numerator), Denominator);

            Numerator /= gcd;
            Denominator /= gcd;
        }

        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return a == 0 ? 1 : a;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is not RationalNumber other)
                return false;

            return Numerator == other.Numerator &&
                   Denominator == other.Denominator;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        public static bool operator ==(RationalNumber? a, RationalNumber? b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a is null || b is null)
                return false;

            return a.Equals(b);
        }

        public static bool operator !=(RationalNumber? a, RationalNumber? b)
        {
            return !(a == b);
        }

        public static bool operator <(RationalNumber a, RationalNumber b)
        {
            return (long)a.Numerator * b.Denominator <
                   (long)b.Numerator * a.Denominator;
        }

        public static bool operator >(RationalNumber a, RationalNumber b)
        {
            return b < a;
        }

        public static bool operator <=(RationalNumber a, RationalNumber b)
        {
            return !(a > b);
        }

        public static bool operator >=(RationalNumber a, RationalNumber b)
        {
            return !(a < b);
        }

        public static RationalNumber operator +(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(
                a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                a.Denominator * b.Denominator
            );
        }

        public static RationalNumber operator -(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(
                a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                a.Denominator * b.Denominator
            );
        }

        public static RationalNumber operator *(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(
                a.Numerator * b.Numerator,
                a.Denominator * b.Denominator
            );
        }

        public static RationalNumber operator /(RationalNumber a, RationalNumber b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException("Деление на нулевую дробь невозможно.");

            return new RationalNumber(
                a.Numerator * b.Denominator,
                a.Denominator * b.Numerator
            );
        }

        public static RationalNumber operator %(RationalNumber a, RationalNumber b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException("Деление на нулевую дробь невозможно.");

            RationalNumber quotient = a / b;

            int integerPart = quotient.Numerator / quotient.Denominator;

            return a - b * new RationalNumber(integerPart, 1);
        }

        public static RationalNumber operator ++(RationalNumber a)
        {
            return a + new RationalNumber(1, 1);
        }

        public static RationalNumber operator --(RationalNumber a)
        {
            return a - new RationalNumber(1, 1);
        }

        public static implicit operator RationalNumber(int value)
        {
            return new RationalNumber(value, 1);
        }

        public static explicit operator RationalNumber(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                throw new ArgumentException("Нельзя преобразовать NaN или Infinity.");

            const int precision = 1000000;

            return new RationalNumber(
                (int)Math.Round(value * precision),
                precision
            );
        }

        public static explicit operator int(RationalNumber value)
        {
            return value.Numerator / value.Denominator;
        }

        public static implicit operator float(RationalNumber value)
        {
            return (float)value.Numerator / value.Denominator;
        }
    }
}
