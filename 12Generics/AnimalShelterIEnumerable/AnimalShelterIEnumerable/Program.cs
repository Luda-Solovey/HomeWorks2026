using IEnumerableMyList;

namespace AnimalShelterIEnumerable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog1 = new Dog("Buddy");
            Cat cat1 = new Cat("Whiskers");
            Dog dog2 = new Dog("Max");
            Dog dog3 = new Dog("Charlie");
            //Dog dog4 = new Dog("Rocky");

            MyList<Animal> shelter = new ();
            shelter.Add(dog1);
            shelter.Add(cat1);
            shelter.Add(dog2);
            shelter.Add(dog3);
            //shelter.Add(dog4);

            //shelter.Remove(cat1);

            //shelter.RemoveAt(1);

            shelter.Insert(2, new Dog("Tuzick"));

            //Animal[] newanimalsArray = new Animal[8];
            //shelter.CopyTo(newanimalsArray, 1);

            //int index = shelter.IndexOf(dog3);
            //Console.WriteLine($"Index of {dog3.Name}: {index}");


            foreach (Animal animal in shelter)
            {
                Console.WriteLine($"Animal Name: {animal.Name}, Type: {animal.Type}");
            }


            foreach (Animal animal in shelter)
            {
                Console.WriteLine($"Animal Name: {animal.Name}, Type: {animal.Type}");
            }
        }
    }
}
