namespace CarCollection
{
    internal class Program
    {
        /// <summary>
        ///Завдання 2
        ///Використовуючи Visual Studio, створіть проект за шаблоном Console Application.Створіть клас CarCollection. 
        ///Реалізуйте у найпростішому наближенні можливість використання екземпляра для створення парку машин.
        ///Мінімально необхідний інтерфейс взаємодії з екземпляром повинен включати метод додавання машин з назвою машини і року її випуску,
        ///індексатор для отримання значення елемента за вказаним індексом і властивість тільки для читання для отримання загальної кількості елементів. 
        ///Створіть спосіб видалення всіх машин автопарку.
        /// </summary>
        /// 

        static void Main(string[] args)
        {
            Car car1 = new PassengerCar("Toyota", "Camry", 2020);
            Car car2 = new Lorry("Volvo", "FH16", 2019);
            Car car3 = new PassengerCar("Honda", "Civic", 2014);

            CarCollection carCollection = new CarCollection([car1, car2, car3]);

            for (int i = 0; i < carCollection.CarAmount; i++)
            {
                Car car = carCollection[i];
                Console.WriteLine($"Car {i + 1}: {car.Name} {car.Model} ({car.ReleaseYear})");
            }

            carCollection.Clean();
        }
    }
}
