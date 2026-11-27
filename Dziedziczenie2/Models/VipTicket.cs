using System;
using System.Collections.Generic;
using System.Text;

namespace Dziedziczenie2.Models
{
    public class VipTicket : Ticket
    {
        public decimal Surcharge { get; }
        public VipTicket(string name, decimal basePrice, decimal surcharge) : base(name, basePrice)
        {
            Surcharge = surcharge;
        }
        public override decimal GetPrice()
        {
            return base.GetPrice() + Surcharge;
        }
        public override string ToString()
        {
            return base.ToString() + " (VIP)";
        }
    }
}
