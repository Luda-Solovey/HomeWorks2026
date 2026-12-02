namespace CarCollection
{
    internal class PassengerCar : Car
    {
        public string Dimensions { get; }
        public PassengerCar(string name, string model, int releaseYear) : base(name, model, releaseYear)
        {
            Dimensions = "4 x 5";
        }
    }
}
