namespace WorkerApp
{
    public struct Worker
    {
        public string SurnameAndInitials { get; set; }

        public Position Position { get; set; }

        public int YearOfEmployment { get; set; }

        public readonly int ExpirienceInYear => DateTime.Now.Year - YearOfEmployment; 

        public Worker(string surnameAndInitials, Position position, int yearOfEmployment)
        {
            SurnameAndInitials = surnameAndInitials;
            Position = position;
            YearOfEmployment = yearOfEmployment;
        }


    }
}
