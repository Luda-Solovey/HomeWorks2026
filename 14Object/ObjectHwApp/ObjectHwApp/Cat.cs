namespace ObjectHwApp
{
    public class Cat(string color, string breed, string gender) : ICloneable
    {
        public string? Name { get; set; } 

        public string Breed { get; set; } = breed;

        public int? Age { get; set; } 

        public decimal Weight { get; set; }

        public string Color { get; set; } = color;


        public string Gender { get; set; } = gender;

        public override string ToString()
        {
            return $"Колір: {Color}, Порода: {Breed}, Стать: {Gender}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Cat cat)
            {
                return Breed == cat.Breed && Color == cat.Color && Gender == cat.Gender;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Breed, Color, Gender);
        }

        public object Clone()
        {
            var clonedPerson = MemberwiseClone() as Cat;

            return clonedPerson!;
        }
    }
}
