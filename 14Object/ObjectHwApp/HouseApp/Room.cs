namespace HouseApp
{
    public class Room
    {
        public string Name { get; set; }
        public decimal Length { get; set; }
        public decimal Latitude { get; set; }

        public Room(string name, decimal length, decimal latitude)
        {
            Name = name;
            Length = length;
            Latitude = latitude;
        }
    }
}
