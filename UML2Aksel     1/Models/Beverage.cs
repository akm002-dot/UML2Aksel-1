using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace UML2Aksel1.Models
{
    public class Beverage : MenuItem
    {
        public bool Alcohol { get; set; }

      
        public Beverage(string name, double price, string description, MenuType menuType, bool alcohol) : base(name, price, description, menuType)
        { 
            Alcohol = alcohol;
        }

        public override string ToString()
        {
            return base.ToString() + $", Drink contains alcohol: {Alcohol}";

        }

    }
}
