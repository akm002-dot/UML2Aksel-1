using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML2Aksel1.Models
{
    public class Sandwich : MenuItem
    {
        public bool Vegan { get; set; }


        public Sandwich(string name, double price, string description, MenuType menuType, bool vegan) : base(name, price, description, menuType)
        {

            Vegan = vegan;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Sandwich vegan: {Vegan}";
        }

    }
}
