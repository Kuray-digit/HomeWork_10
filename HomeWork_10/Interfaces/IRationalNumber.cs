namespace Program.Interfaces
{
    public interface IRationalNumber
    {
        int Numerator { get; }
        int Denominator { get; }

        string ToString();
    }
}
