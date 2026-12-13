namespace ShopApp
{
    public class NotFoundShopException(string message) : Exception(message)
    {
        public string? StoreName { get; set; }
    }
}
