namespace WorkerApp
{
    public class WrongYearFormatException : Exception
    {
        public WrongYearFormatException(string message)
        : base(message) { }

        public WrongYearFormatException(string message, Exception inner)
        : base(message, inner) { }

        public static int MinYear => 1990;

        public static int MaxYear => DateTime.Now.Year;
    }
}
