namespace NumberAppHW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///Домашнє завдання по операторам. Створити структуру Number є значення її як числа і опис як стрінг. ПРодумати конструктор. Також властивість IsPositive - true якщо чсло доддатнє. Якщо відємне в опис стрінгом додається слово мінус 
            ///перевантажити всі оператори +, -, *, /, ++, —, %, == != > < >= <= ++. —
            ///Таокж методи GatHashCode, Equals, ToString

            var number1 = new Number(12, "ordinary number");
            var number2 = new Number(-78.3m, "decimal number");

            var number3 = number1 + number2;
            Console.WriteLine(number3.NumberValue);

            var number4 = number1 - number2;
            Console.WriteLine(number4.NumberValue);

            var number5 = number1 * number2;
            Console.WriteLine(number5.NumberValue);

            var number6 = number1 / number2;
            Console.WriteLine(number6.NumberValue);

            var isLessOrEqual = number1 <= number2;
            Console.WriteLine(isLessOrEqual);

            var isBiggerOrEqual = number1 >= number2;
            Console.WriteLine(isBiggerOrEqual);

            var zero = new Number(0, "Zero");
            Console.WriteLine(zero.IsPositive);
        }
    }
}
