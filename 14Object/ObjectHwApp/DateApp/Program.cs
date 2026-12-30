namespace DateApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Date date1 = new Date(26, 12, 2026);
            Date date2 = new Date(20, 12, 2026);

            var date3 = date1 - date2;
            Console.WriteLine(date3);

            var date4 = date1 + 6;
            Console.WriteLine(date4);
        }
    }
}
