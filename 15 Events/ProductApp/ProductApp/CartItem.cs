namespace ProductApp
{
    public class CartItem(int number, Product product, decimal amount)
    {
        public Product Product { get; set; } = product;

        public decimal Amount { get; set; } = amount;

        public int NumberInCart { get; set; } = number;

        public decimal TotalSum => Product.Price * Amount;

    }
}
