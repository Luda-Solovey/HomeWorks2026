namespace GenericsMagicBag
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bag = new MagicBag();

            Girl girl = new Girl();

            var girlBag = new MagicBag();
            string girlPresent = bag.GetPresent(girl);
            Console.WriteLine(girlPresent);

            Boy boy = new Boy();
          //  MagicBag<Boy> boyBag = new MagicBag<Boy>();
            string boyPresent = bag.GetPresent(boy);
            Console.WriteLine(boyPresent);

            Adult adult = new Adult();
          //  MagicBag<Adult> adultBag = new MagicBag<Adult>();
            string adultPresent = bag.GetPresent(adult);
            Console.WriteLine(adultPresent);

            Dictionary<string, DateTime> dateLastPresent = new Dictionary<string, DateTime>(); //Питання : значення не зберігається
        }
    }
}
