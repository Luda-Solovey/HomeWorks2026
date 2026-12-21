namespace GenericsFacrotyMethod
{
    public class Car
    {
        public string Name { get; }
        public string Model { get; }

        public int RealizeYear { get; }

        public Car(string name, string model, int realizeYear)
        {
            Name = name;
            Model = model;
            RealizeYear = realizeYear;
        }

        public Car() : this("BMW", "X1", 2010) { }

    }
}
