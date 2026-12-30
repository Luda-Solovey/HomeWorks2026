namespace HouseApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var address1 = new Address("Veselaya", "63");
            var listOfRooms = new List<Room>
            {
                new("LivingRoom", 6, 8), 
                new("Guest room", 10, 5)
            };
            var house1 = new House("63", address1, listOfRooms);

            

            var house2 = house1.Clone();
            Console.WriteLine(ReferenceEquals(house1, house2));
            Console.WriteLine(ReferenceEquals(house1.Address, house2.Address));
            Console.WriteLine(ReferenceEquals(house1.Rooms, house2.Rooms));

            Console.WriteLine(new String('-', 80));
            var house3 = house1.DeepClone();
            Console.WriteLine(ReferenceEquals(house1, house3));
            Console.WriteLine(ReferenceEquals(house1.Address, house3.Address));
            Console.WriteLine(ReferenceEquals(house1.Rooms, house3.Rooms));


        }
    }
}
