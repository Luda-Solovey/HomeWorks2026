namespace GenericsMagicBag
{
    public class MagicBag
    {
        public  Dictionary<string, DateOnly> dateLastPresent; //Питання : значення не зберігається

        public MagicBag()
        {
            dateLastPresent = new Dictionary<string, DateOnly>();
        }

        public string GetPresent(IPerson person)
        {
            if(dateLastPresent.TryGetValue(person.PersonType, out DateOnly value) && (value == DateOnly.FromDateTime(DateTime.Today)))
            {
                return "You have already got a present today!";
            }

            Present present = GeneratePresent(person);
            dateLastPresent[person.PersonType] = DateOnly.FromDateTime(DateTime.Today);
            return present.ToString();
        }

        private Present GeneratePresent(IPerson person) => person switch
            {
                Boy => Present.Car,
                Girl => Present.Doll,
                _ => Present.Socks,
            };
    }
}
