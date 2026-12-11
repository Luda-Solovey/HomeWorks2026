using System.Collections;

namespace ExceptionsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Введіть ділене:");
            decimal dividend = decimal.TryParse(Console.ReadLine(), out decimal parsedDividend) ? parsedDividend : 0;

            Console.WriteLine("Введіть дільник:");
            decimal divisor = decimal.TryParse(Console.ReadLine(), out decimal parsedDivisor) ? parsedDivisor : 0;

            try
            {
                decimal result = Calculator.Divide(dividend, divisor);
                Console.WriteLine($"Result: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Method: {ex.TargetSite}");
                Console.WriteLine($"Klass: {ex.TargetSite?.DeclaringType?.Name}");
                Console.WriteLine($"Klass: {ex.Data["Klass"]}"); //класс через Data
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.WriteLine("Additional Information:");

                foreach (DictionaryEntry item in ex.Data)
                {
                    Console.WriteLine($"  {item.Key}: {item.Value}");
                }
            }
        }
    }
}
