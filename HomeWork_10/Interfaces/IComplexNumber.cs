namespace Program.Interfaces
{
    public interface IComplexNumber
    {
        double Real { get; }
        double Imaginary { get; }

        string ToString();
    }
}
