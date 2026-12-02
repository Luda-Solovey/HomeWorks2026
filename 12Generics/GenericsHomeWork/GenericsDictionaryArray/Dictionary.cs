namespace GenericsDictionaryArray
{
    internal class Dictionary<TKey, TValue>
    {
        private TKey[] keys;
        private TValue[] values;

        private int elementsAmount;
        public Dictionary()
        {
            keys = new TKey[10];
            values = new TValue[10];
            elementsAmount = 0;
        }

        public void Add(TKey key, TValue value)
        {
            if (elementsAmount == keys.Length)
            {
                Array.Resize(ref keys, keys.Length * 2);
                Array.Resize(ref values, values.Length * 2);
            }

            keys[elementsAmount] = key;
            values[elementsAmount] = value;
            elementsAmount++;
        }

        public TValue this[TKey key]
        {
            get
            {
                for (int i = 0; i < elementsAmount; i++)
                {
                    if (Equals(keys[i], key))
                    {
                        return values[i];
                    }

                }

                throw new KeyNotFoundException($"Key '{key}' not found in the dictionary.");// Питання: що тут правильно повертати, якщо передали не валідний індекс
            }
        }

        public int ElementsAmount => elementsAmount;
    }
}
