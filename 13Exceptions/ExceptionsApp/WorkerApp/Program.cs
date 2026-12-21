namespace WorkerApp
{
    public class Program
    {
        /// <summary>
        /// Завдання 2
        ///Потрібно описати структуру з ім'ям Worker, що містить такі поля:
        ///• прізвище та ініціали працівника;
        ///• назва займаної посади;
        ///• рік надходження працювати.
        ///Написати програму, яка виконує такі дії:
        ///• введення з клавіатури даних до масиву, що складається з п'яти елементів типу Worker (записи мають бути впорядковані за абеткою);
        ///• якщо значення року введено не у відповідному форматі видає виняток;
        ///• виведення на екран прізвища працівника, стаж роботи якого перевищує введене значення.
        /// </summary>
        /// 
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Worker[] workers = new Worker[2];

            int i = 0;
            while(i < workers.Length)
            {
                Console.WriteLine($"Enter name and initials of the {i +1} worker");
                string? name = Console.ReadLine();
                if (name is null)
                {
                    Console.WriteLine("Initials aren't entered");
                    continue; //повертаємось на початок циклу, щоб користувач міг ввести дані ще раз
                }

                Console.WriteLine($"Enter positions for {i + 1} worker:\r\n                Manager,\r\n                Developer,\r\n                Designer");
                string? enteredPosition = Console.ReadLine();
                bool isPositionParsed = Enum.TryParse<Position>(enteredPosition,
                                                                true,
                                                                out Position position);
                if (isPositionParsed == false)
                {
                    Console.WriteLine("Entered wrong position");
                    continue; //повертаємось на початок циклу, щоб користувач міг ввести дані ще раз
                }

                Console.WriteLine($"Enter year of employment");
                string? enteredYear = Console.ReadLine();
                if (!int.TryParse(enteredYear, out int year))
                {
                    throw new WrongYearFormatException("Invalid format of year!");
                }

                if (year < WrongYearFormatException.MinYear ||
                    year > WrongYearFormatException.MaxYear)
                {
                    throw new WrongYearFormatException($"Year must been between " +
                        $"{WrongYearFormatException.MinYear}" +
                        $" and {WrongYearFormatException.MaxYear}");
                }

                Console.WriteLine("", 50);
                Console.WriteLine(new string('-', 50));

                workers[i++] = new Worker
                {
                    SurnameAndInitials = name,
                    Position = position,
                    YearOfEmployment = year
                };
            }

            Console.WriteLine("Введіть стаж, більше якого треба відобразити працівників:");
            int minExperience = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("Працівники з стажем більше ніж {0}:", minExperience);
            foreach (Worker worker in workers)
            {
                if (worker.ExpirienceInYear > minExperience)
                {
                    Console.WriteLine($"Name: {worker.SurnameAndInitials}");
                    Console.WriteLine($"Experience: {worker.ExpirienceInYear}");
                    Console.WriteLine($"Position: {worker.Position}");
                }
            }

        }
    }
}
