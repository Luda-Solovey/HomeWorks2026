namespace GenericsFacrotyMethod
{
    internal class Program
    {
        /// <summary>
        /// Завдання 7
        ///Використовуючи Visual Studio, створіть проект за шаблоном Console Application.
        ///Створіть узагальнений клас MyClass, що містить статичний фабричний метод – T FacrotyMethod(), 
        ///який породжуватиме екземпляри типу, вказаного як параметр типу (покажчика місця заповнення типом – Т). 
        ///Яким має бути тип, що підставляється під T?
        /// </summary>


        static void Main(string[] args)
        {
            Car car = MyClass<Car>.FacrotyMethod();

            Console.WriteLine(car.GetType());
            Console.WriteLine(car.GetType().Name);
            Console.WriteLine(car.Name);
            Console.WriteLine(car.Model);
            Console.WriteLine(car.RealizeYear);

        }
    }
}
