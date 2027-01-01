namespace ProductApp
{
    public class CartEventArgs(decimal totalAmount) : EventArgs
    {
        public decimal TotalAmount { get; set; } = totalAmount;
        public decimal Discount { get; set; } = 0;
    }
}
