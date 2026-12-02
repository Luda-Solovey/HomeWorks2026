using System;
using System.Collections.Generic;
using System.Text;

namespace CarCollection
{
    internal class Lorry : Car
    {
        public string Dimensions { get; }
        public Lorry(string name, string model, int releaseYear) : base(name, model, releaseYear)
        {
            Dimensions = "8 x 10";
        }
    }
}
