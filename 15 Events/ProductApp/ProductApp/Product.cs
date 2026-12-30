using System.Collections;

namespace ProductApp
{
    public class Product : IList<CartItem>
    {
        public CartItem this[int index] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int Id { get; set; }
        public int ProductId { get; set; }
            public string Name { get; set; }

        public int Count => throw new NotImplementedException();

        public bool IsReadOnly => throw new NotImplementedException();

        public void Add(CartItem item)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public bool Contains(CartItem item)
        {
            throw new NotImplementedException();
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
