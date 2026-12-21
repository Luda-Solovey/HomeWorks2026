using System;
using System.Collections.Generic;
using System.Linq;

// Інтерфейс
// це приклад копайлота, якщо треба реалізувати патерн Прототип через власний інтерфейс
// який буде повертати не object, як в інтерфейсі IClonable
//а щоб одразу повертати потрібний тип
public interface IPrototype<T>
{
    T Clone();
}

// Клас власника
public class Owner : IPrototype<Owner>
{
    public string Name { get; set; } = string.Empty;

    public Owner Clone()
    {
        return (Owner)MemberwiseClone();
    }
}

// Клас тварини
public class Animal : IPrototype<Animal>
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public Owner Owner { get; set; } = new();

    public Animal Clone()
    {
        Animal clone = (Animal)MemberwiseClone();

        clone.Owner = Owner.Clone();

        return clone;
    }
}

// Клас зоопарку
public class Zoo : IPrototype<Zoo>
{
    public string Name { get; set; } = string.Empty;

    public List<Animal> Animals { get; set; } = new();

    public Zoo Clone()
    {
        Zoo clone = (Zoo)MemberwiseClone();

        clone.Animals = Animals
            .Select(animal => animal.Clone())
            .ToList();

        return clone;
    }
}

// Головна програма
public class Program
{
    public static void Main()
    {
        Zoo zoo1 = new Zoo
        {
            Name = "Мій зоопарк",

            Animals = new List<Animal>
            {
                new Animal
                {
                    Name = "Барсик",
                    Age = 3,
                    Owner = new Owner
                    {
                        Name = "Олена"
                    }
                },

                new Animal
                {
                    Name = "Рекс",
                    Age = 5,
                    Owner = new Owner
                    {
                        Name = "Марія"
                    }
                }
            }
        };

        // Створюємо глибоку копію
        Zoo zoo2 = zoo1.Clone();

        // Змінюємо копію
        zoo2.Name = "Новий зоопарк";

        zoo2.Animals[0].Name = "Мурчик";

        zoo2.Animals[0].Owner.Name = "Анна";

        zoo2.Animals.Add(new Animal
        {
            Name = "Бім",
            Age = 2,
            Owner = new Owner
            {
                Name = "Ірина"
            }
        });

        Console.WriteLine("ОРИГІНАЛ:");

        PrintZoo(zoo1);

        Console.WriteLine("\nКОПІЯ:");

        PrintZoo(zoo2);

        Console.WriteLine("\nПЕРЕВІРКА ПОСИЛАНЬ:");

        Console.WriteLine(
            ReferenceEquals(zoo1, zoo2));

        Console.WriteLine(
            ReferenceEquals(zoo1.Animals, zoo2.Animals));

        Console.WriteLine(
            ReferenceEquals(
                zoo1.Animals[0],
                zoo2.Animals[0]));

        Console.WriteLine(
            ReferenceEquals(
                zoo1.Animals[0].Owner,
                zoo2.Animals[0].Owner));
    }

    private static void PrintZoo(Zoo zoo)
    {
        Console.WriteLine($"Зоопарк: {zoo.Name}");

        foreach (Animal animal in zoo.Animals)
        {
            Console.WriteLine(
                $"{animal.Name}, {animal.Age} років, " +
                $"власник: {animal.Owner.Name}");
        }
    }
}
