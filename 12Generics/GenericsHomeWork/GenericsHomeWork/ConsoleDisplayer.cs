namespace GenericsHomeWork
{
    public static class ConsoleDisplayer
    {
        public static string Concat<T1, T2>(T1 a, T2 b, char symbol)
        {
            string result = $"{a?.ToString()}  {symbol}  {b?.ToString()}";

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine(result);
            Console.ResetColor();
            return result;
        }
    }
}
