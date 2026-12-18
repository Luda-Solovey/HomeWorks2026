namespace CarCollection
{
    public abstract class Car(string name, string model, int releaseYear) 
    {
        public string Name { get; set; } = name;
        public string Model { get; } = model;
        public int ReleaseYear { get; } = releaseYear;

    }
}
