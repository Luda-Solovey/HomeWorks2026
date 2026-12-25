namespace NumberAppHW
{
    public struct Number(decimal number)
    {
        public decimal NumberValue { get; set; } = number;
        public string Description => $"Number {(!IsPositive ? "minus" : string.Empty)} {field}";
        public readonly bool IsPositive => (NumberValue >= 0);
        public override string ToString() => $"Number {NumberValue}, {Description}";

        public override readonly bool Equals(object? obj)
        {
            if (obj is Number other)
            {
                return NumberValue == other.NumberValue;
            }

            return false;
        }

        public override int GetHashCode() => NumberValue.GetHashCode();

        public static Number operator + (Number left, Number right) =>
                  new Number(left.NumberValue + right.NumberValue);

        public static Number operator -(Number left, Number right) => new Number(left.NumberValue - right.NumberValue);

        public static Number operator / (Number left, Number right)
        {
            if (right.NumberValue == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero!");
            }

            return new Number(left.NumberValue / right.NumberValue);
        }

        public static Number operator *(Number left, Number right) => 
                  new Number(left.NumberValue * right.NumberValue);

        public static Number operator ++ (Number number)
        {
            number.NumberValue++;
            return number;
        }

        public static Number operator -- (Number number)
        {
            number.NumberValue--;
            return number;
        }

        public static bool operator == (Number left, Number right) => left.Equals(right);

        public static bool operator != (Number left, Number right) => !left.Equals(right);

        public static bool operator > (Number left, Number right) => left.NumberValue > right.NumberValue;

        public static bool operator < (Number left, Number right) => left.NumberValue < right.NumberValue;

        public static bool operator <=(Number left, Number right) => left.NumberValue <= right.NumberValue;

        public static bool operator >=(Number left, Number right) => left.NumberValue >= right.NumberValue;

        public static decimal operator % (Number left, Number right) => left.NumberValue % right.NumberValue;

        public static implicit operator decimal(Number number) //implicit - неявне перетворення
        {
            return number.NumberValue;
        }
        public static explicit operator Number(decimal decimalNumber) //explicit - явне перетворення
        {
            return new Number(decimalNumber);
        }

    }
}
