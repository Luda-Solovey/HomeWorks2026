namespace ProductApp
{
    public class EventSubscriber
    {
        public string EventId { get; set; }
        public void OnBigOrder(object sender, EventArgs e)
        {
            CartEventArgs arg = e as CartEventArgs;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Big Order! {arg?.TotalAmount}");
            Console.ResetColor();
        }
    }
}
