namespace AnimalShelterIEnumerable
{
    public abstract class Animal
    {
        public string Name { get; }

        public AnimalType Type { get;  }

        protected Animal(string name, AnimalType type)
        {
            Name = name;
            Type = type;
        }
    }
}
