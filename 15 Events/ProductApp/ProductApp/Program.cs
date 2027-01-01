namespace ProductApp
{
    internal class Program
    {
        public static void OnBigOrder(object? sender, EventArgs? e)
        {
            CartEventArgs arg = e as CartEventArgs;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Big Order! {arg?.TotalAmount}");
            Console.ResetColor();
        }

        static void Main(string[] args)
        {

            Product product1 = new("Water", 800);
            Product product2 = new("Sugar", 500);

            CartItem item1 = new(1, product1, 10);
            CartItem item2 = new(2, product2, 300);

            var cart = new Cart();         

            cart.BigOrderEvent += OnBigOrder;
            cart.Add(item1);
            cart.Add(item2);

            Console.WriteLine($"Total amount {cart.CheckTotalAmount()}");




        }
    }
}
