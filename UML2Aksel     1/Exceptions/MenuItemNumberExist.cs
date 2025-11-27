using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Models;

namespace UML2Aksel1.Exceptions
{
    public class MenuItemNumberExist : Exception
    {
        public MenuItemNumberExist(string menuItem)
   
        : base($"{menuItem} name already exists.")
        {
        }
    }
}
