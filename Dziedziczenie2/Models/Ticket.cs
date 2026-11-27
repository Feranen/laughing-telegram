using System;
using System.Collections.Generic;
using System.Text;

namespace Dziedziczenie2.Models
{
    public class Ticket
    {
        public string Name { get; } = string.Empty;
        public decimal BasePrice { get; }
        public Ticket(string name, decimal basePrice)
        {
            Name = name;
            BasePrice = basePrice;
        }
        

        public virtual decimal GetPrice() => BasePrice;

        public override string ToString()
        {
            return $"{Name}: {GetPrice()}";
        }

    }
}
