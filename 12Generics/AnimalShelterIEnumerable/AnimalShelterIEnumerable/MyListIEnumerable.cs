using System.Collections;

namespace AnimalShelterIEnumerable
{
    public class MyList<T> : IEnumerable<T>, ICollection<T>, IList<T>   
    {
        private T?[] _array;

        private int _count; //фактична кількість елементів у списку (заповнених, не null)

        public int Count => _count;

        public bool IsReadOnly => false;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new ArgumentOutOfRangeException("Index is out of range");//Питання: чи варто викидати виняток, якщо індекс виходить за межі масиву, чи краще повертати null?
                }

                return _array[index] ?? throw new InvalidOperationException("Animal not found");
            }

            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new ArgumentOutOfRangeException("Index is out of range");
                }
                _array[index] = value;
            }
        }

        public MyList()
        {
            _array = new T[5];
        }

         IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return new MyListlEnumerator(this);
        }

        public MyListlEnumerator GetEnumerator()
        {
            return new MyListlEnumerator(this);
        }

        public struct MyListlEnumerator : IEnumerator<T>
        {
            private readonly MyList<T> _list;

            private int _position = -1;

            public MyListlEnumerator( MyList<T> list)
            {
                _list = list;
            }
            public readonly T Current => _list[_position];

            readonly object IEnumerator.Current => Current!;

            public void Dispose()
            {
                Reset();
            }

            public bool MoveNext()
            {
                ++_position;
                return _position < _list.Count;
            }

            public void Reset()
            {
                _position = -1;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(T item)
        {
            if (_count == _array.Length)
            {
                ResizeArray();
            }

            _array[_count++] = item;
        }

        private void ResizeArray()
        {
            var newArray = new T?[_array.Length * 2];
            for (int i = 0; i < _count; ++i)
            {
                newArray[i] = _array[i];
            }
            _array = newArray;
        }

        public void Clear()
        {
            _array = new T[4];
            _count = 0;
        }

        public bool Contains(T item)
        {
            return (IndexOf(item) != -1);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            if (array.Length <= _count)
            {
                throw new ArgumentException("New array is too small");
            }

            if (arrayIndex < 0 || arrayIndex >= array.Length)
            {
                throw new ArgumentOutOfRangeException("Array index is out of range");
            }

            for (int i = 0; i < _count; ++i)
            {
                array[arrayIndex + i] = _array[i]!;
            }
        }

        public bool Remove(T item)
        {
            for (int i = 0; i < _count; ++i)
            {
                if (_array[i]?.Equals(item) == true)
                {
                    for (int j = i; j < _count - 1; ++j)
                    {
                        _array[j] = _array[j + 1];
                    }
                    --_count;
                    _array[_count] = default;
                    return true;
                }
            }
            return false;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_array[i]?.Equals(item) == true)
                {
                    return i;
                }
            }
            return -1;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count)
            {
                throw new ArgumentOutOfRangeException("Index is out of range");
            }
            if (_count + 1 == _array.Length)
            {
                ResizeArray();
            }
            for (int i = _count; i > index; --i)
            {
                _array[i] = _array[i - 1];
            }
            _array[index] = item;
            ++_count;

        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException("Index is out of range");
            }

            for(int i = index; i < _count - 1; i++)
            {
                _array[i] = _array[i + 1];
            }
            _count--;
            _array[_count] = default;
        }
    }
}