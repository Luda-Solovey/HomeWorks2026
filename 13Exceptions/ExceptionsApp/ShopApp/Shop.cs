namespace ShopApp
{
    public class Shop(string name, string address)
    {
        public string Name { get; } = name;

        public string Address { get; } = address;

        public List<Price>? Gogods { get; set; }
    }
}
