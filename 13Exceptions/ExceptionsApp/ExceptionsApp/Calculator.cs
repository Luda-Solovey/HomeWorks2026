namespace ExceptionsApp
{
    public static class Calculator
    {
        public static decimal Divide(decimal dividend, decimal divisor)
        {
            if (divisor == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.")
                {
                    Data = { 
                             { "Dividend", dividend },
                             { "Divisor", divisor } , 
                             { "Klass", "Calculator" } ,
                             { "DateTimeOfException", DateTime.Now }    
                           }
                };
            }
            return dividend / divisor;
        }
    }
}
