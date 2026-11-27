using System;
using System.Collections.Generic;
using System.Text;

namespace Dziedziczenie2.Models.Task
{
    public class Product
    {
        public string _name { get; private set; } = "";
        public decimal _price { get; private set; }
        public int _quantity { get; private set; }

        public Product(string name,decimal price, int quantity) 
        {
            _name = name;
            _price = price;
            _quantity = quantity;
        }
        public Product(string name, decimal price) : this(name, price, 0) { }

        public Product(Product p) 
        {
            p._name = _name;
            p._price = _price;
            p._quantity = _quantity;
        }

        public decimal TotalValue => _price * _quantity;
        public bool ChangePrice()
        {
            if (_price >= 0)
            {
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"{_name}, {_price}, {_quantity}";
        }
    }
}
