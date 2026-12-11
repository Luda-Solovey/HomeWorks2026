namespace WorkerApp
{
    public struct Worker
    {
        public string SurnameAndInitials { get; }

        public Position Position { get; }

        public int YearOfEmployment { get; }

        public Worker(string surnameAndInitials, Position position, int yearOfEmployment)
        {
            SurnameAndInitials = surnameAndInitials;
            Position = position;
            YearOfEmployment = yearOfEmployment;
        }


    }
}
