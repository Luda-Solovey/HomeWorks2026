namespace HouseApp
{
    public class House
    {
        private string houseNumber;

        public Address Address { get; set; }
        public List<Room> Rooms { get; set; }

        public House(string number, Address address, List<Room>? rooms = null)
        {
            houseNumber = number;
            Address = address;
            Rooms = rooms ?? [];
        }

        //поверхневе копіюванняmm
        public House Clone()
        {
            return (House)MemberwiseClone();
        }

        //глибоке копіювання
        public House DeepClone()
        {
            var copiedHouse = (House)MemberwiseClone();

            copiedHouse.Address = new Address
            {
                City = this.Address.City,
                HouseNumber = houseNumber
            };

            copiedHouse.Rooms = new List<Room>(Rooms);

            return copiedHouse;
        }

    }
}
