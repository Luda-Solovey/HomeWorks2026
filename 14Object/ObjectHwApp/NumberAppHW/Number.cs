namespace NumberAppHW
{
    public struct Number
    {
        public decimal NumberValue { get; set; }
        public string Description
        {
            get
            {
                if (NumberValue < 0)
                {
                    return field = "Minus" + field;
                }
                else
                {
                    return field;
                }
            }

            set;
        }

        public bool IsPositive
        {
            get
            {
                if (NumberValue >= 0)
                {
                    return true;
                }
                return false;
            }
        }

        public Number(decimal number, string description)
        {
            NumberValue = number;
            Description = description;
        }

        public override string ToString()
        {
            return $"Number {NumberValue}, {Description}";
        }

        public override readonly bool Equals(object? obj)
        {
            if (obj is Number other)
            {
                return NumberValue == other.NumberValue;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return NumberValue.GetHashCode();
        }

        public static Number operator + (Number left, Number right)
        {
            var newNumber = new Number()
            {
                NumberValue = left.NumberValue + right.NumberValue

            };
            return newNumber;
        }

        public static Number operator - (Number left, Number right)
        {
            var newNumber = new Number()
            {
                NumberValue = left.NumberValue - right.NumberValue
            };
            return newNumber;
        }

        public static Number operator / (Number left, Number right)
        {
            if (right.NumberValue == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero!");
            }

            return new Number()
            {
                NumberValue = left.NumberValue / right.NumberValue
            };
        }

        public static Number operator * (Number left, Number right)
        {
            return new Number()
            {
                NumberValue = left.NumberValue * right.NumberValue
            };
        }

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

        public static bool operator == (Number left, Number right)
        {
            if(left.NumberValue == right.NumberValue)
            {
                return true;
            }
            return false;
        }

        public static bool operator != (Number left, Number right)
        {
            if (left.NumberValue != right.NumberValue)
            {
                return true;
            }
            return false;
        }

        public static bool operator <= (Number left, Number right)
        {
            if (left.NumberValue <= right.NumberValue)
            {
                return true;
            }

            return false;
        }

        public static bool operator >= (Number left, Number right)
        {
            if (left.NumberValue >= right.NumberValue)
            {
                return true;
            }

            return false;
        }
    }
}
