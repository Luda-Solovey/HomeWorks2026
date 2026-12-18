namespace ObjectHwApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var cat1 = new Cat("Білий", "Британка", "Кішка");
            var cat2 = new Cat("Чорний", "Сіамський", "Кіт");
            var cat3 = new Cat("Рижий", "Дворовий", "Кіт");

            //Клонування
            //після клонування cat1 і cat2 будуть різними об'єктами
            //Поля значущих типів будуть скопійовані
            //Поля посилальних типів міститимуть посилання на ті самі об'єкти
            //MemberwiseClone створює копію саме того об'єкта, на якому був викликаний
            
            //сучасний підхід через оператор is
            if (cat2.Clone() is Cat cat4)
            {
                Console.WriteLine($"Оригінальний кіт: {cat2}");
                Console.WriteLine($"Склонований кіт:  {cat4}");
                cat4.Name = "Вася";
                cat4.Weight = 3;
            }

            //або через оператор as
            //Cat? cat4 = cat2.Clone() as Cat;
            //Console.WriteLine($"Оригінальний кіт: {cat2}");
            //Console.WriteLine($"Склонований кіт:  {cat4}");
            //cat4?.Name = "Вася";
            //cat4?.Weight = 3;


            Console.WriteLine($"Cat1 and cat2 are equal: {cat1.Equals(cat2)}");

            var hashCode = cat2.GetHashCode();

            var hashc = cat2.Breed.GetHashCode();
            Console.WriteLine(hashc);
            var hashc3 = cat2.Color.GetHashCode();
            Console.WriteLine(hashc3);

        }
    }
}
