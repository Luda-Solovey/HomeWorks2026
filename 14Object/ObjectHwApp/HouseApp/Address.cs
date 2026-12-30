namespace HouseApp
{
    public class Address
    {
        public string City { get; set; } = "Dnipro";
        public string Street { get; set; }

        public string HouseNumber { get; set; }

        public Address(string street, string numberHouse)
        {
            Street = street;
            HouseNumber = numberHouse;
        }

        public Address(string city, string street, string numberHouse)
            : this (street, numberHouse)
        {
            City = city;
        }

        public Address(){}
        
    }
}
