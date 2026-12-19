namespace NumberAppHW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var number1 = new Number(12, "ordinary number");
            var number2 = new Number(-78.3m, "decimal number");

            var number3 = number1 + number2;
        }
    }
}
