namespace DateApp
{
    public class Date
    {
        private int _day;
        private int _month;
        private int _year;

        public Date(int day, int month, int year)
        {
            DateTime date = new DateTime(day, month, year);

            _day = date.Day;
            _month = date.Month;
            _year = date.Year;
        }

        public static int operator -(Date date1,  Date date2)
        {
            DateTime first = new DateTime(date1._day, date1._month, date1._year);

            DateTime second = new DateTime(date2._day, date2._month, date2._year);

            return (first - second).Days;
        }

        public static Date operator +(Date date, int days)
        {
            DateTime currentDate = new DateTime(date._day, date._month, date._year);

            DateTime result = currentDate.AddDays(days);

            return new Date(result.Day, result.Month, result.Year);
        }

        public override string ToString()
        {
            return $"{_day:D2}, {_month:D2}, {_year:D4}";
        }

    }
}
