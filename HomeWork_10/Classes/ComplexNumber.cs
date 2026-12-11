
using Program.Interfaces;

namespace Program.Classes
{
    public class ComplexNumber : IComplexNumber
    {
        public double Real { get; private set; }
        public double Imaginary { get; private set; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(
                a.Real + b.Real,
                a.Imaginary + b.Imaginary
            );
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(
                a.Real - b.Real,
                a.Imaginary - b.Imaginary
            );
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(
                a.Real * b.Real - a.Imaginary * b.Imaginary,
                a.Real * b.Imaginary + a.Imaginary * b.Real
            );
        }

        public static bool operator ==(ComplexNumber? a, ComplexNumber? b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a is null || b is null)
                return false;

            return a.Real == b.Real &&
                   a.Imaginary == b.Imaginary;
        }

        public static bool operator !=(ComplexNumber? a, ComplexNumber? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not ComplexNumber other)
                return false;

            return Real == other.Real &&
                   Imaginary == other.Imaginary;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Real, Imaginary);
        }

        public override string ToString()
        {
            if (Imaginary > 0)
                return $"{Real} + {Imaginary}i";

            if (Imaginary < 0)
                return $"{Real} - {Math.Abs(Imaginary)}i";

            return Real.ToString();
        }
    }
}
