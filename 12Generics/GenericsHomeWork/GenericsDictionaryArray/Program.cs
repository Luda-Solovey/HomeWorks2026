namespace GenericsDictionaryArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///Використовуючи Visual Studio, створіть проект за шаблоном Console Application. 
            ///Створіть клас Dictionary. Реалізуйте у найпростішому наближенні можливість використання його екземпляра
            ///аналогічно екземпляру класу Dictionary із простору імен System.Collections.Generic. 
            ///Мінімально необхідний інтерфейс взаємодії з екземпляром повинен включати метод додавання пар елементів,
            ///індексатор для отримання значення елемента за вказаним індексом і властивість тільки для читання для отримання загальної кількості пар елементів.


            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            dictionary.Add(1, "One");
            dictionary.Add(2, "Two");
            dictionary.Add(3, "Three");
            for (int i = 1; i <= dictionary.ElementsAmount; i++)
            {
                Console.WriteLine($"Key: {i}, Value: {dictionary[i]}");
            }

            //string invalidKey = dictionary[6]; тут випадатиме ексепшен, бо такого ключа немає
        }
    }
}
