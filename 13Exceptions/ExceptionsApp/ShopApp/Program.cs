namespace ShopApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /// <summary>   
            /// Використовуючи Visual Studio, створіть проект за шаблоном Console Application. Потрібно описати структуру з іменем Price, що містить такі поля:
            ///• назва товару;
            ///• назва магазину, де продається товар;
            ///• вартість товару у гривнях.
            ///Написати програму, яка виконує такі дії:
            ///• введення з клавіатури даних до масиву, що складається з двох елементів типу Price(записи мають бути впорядковані в алфавітному порядку за назвами магазинів);
            ///• виведення на екран інформації про товари, що продаються в магазині, назва якого введена з клавіатури(якщо такого магазину немає, вивести виняток).

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            //частина 1 введення даних про товари, що продаються в магазині
            Price[] prices = new Price[2];

            int i = 0;
            while (i < prices.Length)//якщо кількість ітерацій заздалегіть невілома, краще використовувати while, а не for
            {
                Console.WriteLine($"Введіть назву магазину для {i + 1}-го продукту:");
                string? storeName = Console.ReadLine();

                Console.WriteLine($"Введіть назву {i + 1}-го продукту:");
                string? productName = Console.ReadLine();

                Console.WriteLine($"Введіть ціну для {i + 1}-го продукту:");
                decimal cost = decimal.TryParse(Console.ReadLine(), out decimal parsedCost) ? parsedCost : 0;

                if (string.IsNullOrWhiteSpace(productName) || string.IsNullOrWhiteSpace(storeName))
                {
                    Console.WriteLine("Назва продукту та назва магазину не можуть бути порожніми. Спробуйте ще раз.");
                    continue;//повертаємось на початок циклу, щоб користувач міг ввести дані ще раз
                }

                prices[i++] = new Price
                {
                    ProductName = productName,
                    StoreName = storeName,
                    Cost = cost
                };
            }

            Array.Sort(prices, (p1, p2) => string.Compare(p1.StoreName, p2.StoreName, StringComparison.OrdinalIgnoreCase)); //розібратися з цим рядком сортування

            //частина 2 виведення на екран інформації про товари, що продаються в магазині
            Console.WriteLine("\nВведіть назву магазину для виведення інформації:");
            string? searchStore = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(searchStore))
            {
                bool found = false;

                foreach (var price in prices)
                {
                    if (price.StoreName.Equals(searchStore, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Продукт: {price.ProductName}, Ціна: {price.Cost:C}");
                        found = true;
                        return;
                    }
                }

                if (!found)
                {
                    throw new NotFoundShopException($"Магазин '{searchStore}' не знайдено в списку.");
                }
            }
        }
    }
}
