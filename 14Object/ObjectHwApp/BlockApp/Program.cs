namespace BlockApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var block1 = new Block(10, 20, 30, 40);

            var block2 = new Block(50, 60, 70, 80);

            var areEqual = Equals(block1, block2);
            Console.WriteLine(areEqual);

            Console.WriteLine(block1);
        }
    }
}
