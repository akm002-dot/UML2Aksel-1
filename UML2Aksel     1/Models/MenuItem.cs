using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Interfaces;

namespace UML2Aksel1.Models
{
    public class MenuItem : IMenuItem
    {
        private static int _counter = 0;  

        public int No { get; }  
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public MenuType TheMenuType { get; set; }

        public MenuItem(string name, double price, string description, MenuType menuType)
        {
            _counter++;
            No = _counter;
            Name = name;
            Description = description;
            Price = price;
            TheMenuType = menuType;
        }

        public override string ToString()
        {
            return $"No: {No}, Name: {Name}, Price: {Price}, Description: {Description}, The menu type: {TheMenuType}";
        }
    }
}
