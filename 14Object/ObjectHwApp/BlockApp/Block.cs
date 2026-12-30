namespace BlockApp
{
    public class Block
    {
        private readonly decimal _side1;
        private readonly decimal _side2;
        private readonly decimal _side3;
        private readonly decimal _side4;

        public Block(decimal side1, decimal side2, decimal side3, decimal side4)
        {
            _side1 = side1;
            _side2 = side2;
            _side3 = side3;
            _side4 = side4;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Block other)
            {
                return _side1 == other._side1 && _side2 == other._side2 && _side3 == other._side3 && _side4 == other._side4;
            }

            return false;
        }
        public override string ToString()
        {
            return $"{_side1}, {_side2}, {_side3}, {_side4}";
        }
    }
}
