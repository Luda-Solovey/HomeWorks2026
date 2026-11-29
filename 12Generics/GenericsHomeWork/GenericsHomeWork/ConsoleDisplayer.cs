namespace GenericsHomeWork
{
    public static class ConsoleDisplayer
    {
        public static string Concat<T1, T2>(T1 a, T2 b, char symbol)
        {
            string result = $"{a} {symbol} {b}";

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine(result);
            Console.ResetColor();
            return result;
        }
    }
}
