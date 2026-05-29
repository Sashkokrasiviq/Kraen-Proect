using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proekt.Magazin
{
    internal class Sweets : Snacks
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Sweets(string name, decimal price, int quantity) : base(name, price, quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
        public override string ToString()
        {
            return $"{Name} - {Price} - {Quantity}";
        }
    }
}
