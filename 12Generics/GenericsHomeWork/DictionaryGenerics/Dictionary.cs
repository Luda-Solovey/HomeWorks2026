namespace DictionaryGenerics
{
    public class Dictionary<TKey, TValue>
    {
        private readonly List<TKey> keys;
        private readonly List<TValue> values;
        public Dictionary()
        {
            keys = new List<TKey>();
            values = new List<TValue>();
        }
        public void Add(TKey key, TValue value)
        {
            keys.Add(key);
            values.Add(value);
        }
        public TValue this[TKey key]
        {
            get
            {
                int index = keys.IndexOf(key);
                if (index >= 0)
                {
                    return values[index];
                }
                throw new KeyNotFoundException($"Key '{key}' not found in the dictionary.");
            }
        }

        public int ElementsAmount
        {
            get
            {
                return keys.Count;
            }
        }

    }
}
