using System.Collections;

namespace CarCollection
{
    public class CarCollection : IList<Car> // ICarCollection // IEnumerable<T> => ICollection<T> => IList<T>
    {
        private Car?[] _cars; // Питання: тут потрібен nullable тип чи ні?
        private int _count = 0; // фактична кількість машин у колекції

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

        public int Count => _count;

        public bool IsReadOnly => false;

        public Car? this[int index]
        {
            get
            {
                if (index < _count)
                {
                   return _cars[index];
                }

                return null;
            }
            set
            {
                if (index < _count)
                {
                    _cars[index] = value;
                }
            }
        }   

        public CarCollection()
        {
            _cars = new Car[10]; // або інший розмір за потреби
        }

        public void Add(Car car)
        {
            if (_count == _cars.Length / 2)
            {
                var newSize = _cars.Length * 2;
                var newCars = new Car[newSize];
                Array.Copy(_cars, newCars, _cars.Length);
                _cars = newCars;
            }

            _cars[_count++] = car;


            //for (int i = 0; i < _cars.Length; i++)
            //{
            //    if (_cars[i] == null)
            //    {
            //        _cars[i] = car;
            //        return;
            //    }
            //}

            //if (_cars.Count(c => c != null) == 0)
            //{


            //    //throw new InvalidOperationException("Car collection is full.");
            //}
        }

        public void Clear()
        {
            _cars = new Car[10]; // або інший розмір за потреби

                                 //for (int i = 0; i < _cars.Length; i++)
                                 //{
                                 //    _cars[i] = null;
                                 //}
                                 //Питання: чи ось так:
                                 //  Array.Clear(_cars);
        }

        public IEnumerator<Car> GetEnumerator()
        {
            return new CarEnumerator(_cars);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool Contains(Car item)
        {
            return IndexOf(item) != -1;
        }

        public void CopyTo(Car[] array, int arrayIndex)
        {
           Array.Copy(_cars, 0, array, arrayIndex, _count);
        }

        public bool Remove(Car item)
        {
            int index = IndexOf(item);

            if (index != -1)
            {
                RemoveAt(index);
                return true;
            }

            return false;
        }

        public int IndexOf(Car item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_cars[i] == item)
                {
                    return i;
                }
            }

            return -1;
        }

        public void Insert(int index, Car item)
        {
            throw new NotImplementedException();
        }

        public void RemoveAt(int index)
        {


            if (index >= 0 && index < _count)
            { 
                for (int i = index; i < _count - 1; i++)
                {
                    _cars[i] = _cars[i + 1];
                }
                _cars[_count - 1] = null;
                _count--;
            }
        }

        private struct CarEnumerator : IEnumerator<Car>
        {
            private readonly Car?[] _cars;
            private int _position;
            public CarEnumerator(Car?[] cars)
            {
                _cars = cars;
                _position = -1;
            }

            public Car Current => _cars[_position] ?? throw new InvalidOperationException();
            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                _position++;
                if (_position < _cars.Where(c => c != null).Count())
                {
                    return true;
                }

                return false;
            }
            public void Reset()
            {
                _position = -1;
            }
            public void Dispose()
            {
                Reset();
            }

            Dictionary<string, int> dateLastPresent = new Dictionary<string, int>(); //Питання : значення не зберігається
        }
    }
}
