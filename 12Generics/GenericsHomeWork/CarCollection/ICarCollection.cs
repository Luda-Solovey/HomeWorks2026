namespace CarCollection
{
    internal interface ICarCollection
    {
        public void AddCar(Car car);

        public Car this [int index] { get; }

        public int CarAmount { get; }
    }
}
