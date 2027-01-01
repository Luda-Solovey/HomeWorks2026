using System.Collections;

namespace ProductApp
{
    public class Cart : IList<CartItem>
    {
        private List<CartItem> _items;
        public CartItem this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }

        public int Id { get; set; }

        public Cart()
        {
            _items = [];
        }


        public event EventHandler<CartEventArgs> BigOrderEvent;

        public int Count => _items.Count;

        public bool IsReadOnly => false;

        public void Add(CartItem item)
        {
            _items.Add(item);
        }

        public void Clear()
        {
            _items.Clear();
        }

        public bool Contains(CartItem item)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (item == _items[i])
                {
                    return true;
                }
            }
            return false;
        }

        public decimal CheckTotalAmount()
        {
            decimal totalSum = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                totalSum +=  _items[i].TotalSum;
            }

            if (totalSum >= 10000m)
            {
                CartEventArgs args = new(totalSum);
                BigOrderEvent.Invoke(this, args);
            }
            return totalSum;

        }

        public void CopyTo(CartItem[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        public IEnumerator<CartItem> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        public int IndexOf(CartItem item)
        {
            throw new NotImplementedException();
        }

        public void Insert(int index, CartItem item)
        {
            throw new NotImplementedException();
        }

        public bool Remove(CartItem item)
        {
            throw new NotImplementedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
