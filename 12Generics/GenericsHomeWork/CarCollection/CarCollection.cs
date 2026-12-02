namespace CarCollection
{
    public class CarCollection : ICarCollection
    {
        private readonly Car[] _cars;//Питання: тут потрібен nullable тип чи ні?

        public Car this[int index] => _cars[index];

        public int CarAmount
        {
            get  //враховуємо фактичну кількість машин, а не розмір масиву           
            {
                int count = 0;
                foreach (var car in _cars)
                {
                    if (car != null)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public CarCollection(Car[] cars)
        {
            _cars = cars;
        }

        public void AddCar(Car car)
        {
            for (int i = 0; i < _cars.Length; i++)
            {
                if (_cars[i] == null)
                {
                    _cars[i] = car;
                    return;
                }
            }

            throw new InvalidOperationException("Car collection is full.");
        }

        public void Clean()
        {
            for (int i = 0; i < _cars.Length; i++)
            {
                _cars[i] = null;
            }
            //Питання: чи ось так:
            Array.Clear(_cars);
        }
    }
}
