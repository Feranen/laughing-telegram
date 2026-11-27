using System;
using System.Collections.Generic;
using System.Text;

namespace Dziedziczenie2.Models
{
    public class StudentTicket : Ticket
    {
        public StudentTicket(string name, decimal BasePrice) : base(name, BasePrice) { }

        public StudentTicket(Ticket t) : base (t.Name, t.BasePrice)
        {
        }
        public override decimal GetPrice()
        {
            return base.GetPrice() * 0.5m;
        }
    }
}
