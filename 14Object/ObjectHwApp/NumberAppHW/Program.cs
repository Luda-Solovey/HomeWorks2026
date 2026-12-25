namespace NumberAppHW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///Домашнє завдання по операторам. Створити структуру Number є значення її як числа і опис як стрінг. ПРодумати конструктор. Також властивість IsPositive - true якщо чсло доддатнє. Якщо відємне в опис стрінгом додається слово мінус 
            ///перевантажити всі оператори +, -, *, /, ++, —, %, == != > < >= <= ++. —
            ///Таокж методи GatHashCode, Equals, ToString
            ///Додайте можливість ПРИВОДИТИ явно decimal -> Number і не явно Number  -> decimal  ToDo


            var number1 = new Number(12);
            var number2 = new Number(-78.3m);

            var number3 = number1 + number2;
            Console.WriteLine(number3);

            var number4 = number1 - number2;
            Console.WriteLine(number4);

            var number5 = number1 * number2;
            Console.WriteLine(number5);

            var number6 = number1 / number2;
            Console.WriteLine(number6);

            var isLessOrEqual = number1 <= number2;
            Console.WriteLine(isLessOrEqual);

            var isBiggerOrEqual = number1 >= number2;
            Console.WriteLine(isBiggerOrEqual);

            var zero = new Number(0);
            Console.WriteLine(zero.IsPositive);


            Number number7 = new Number(789.3m);
            decimal decimalNumber = number7;  //implicit - неявне перетворення

            decimal number8 = 789.7m;
            Number numberNumber = (Number)number8; //explicit - явне перетворення
        }
    }
}
