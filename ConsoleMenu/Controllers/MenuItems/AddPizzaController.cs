using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Interfaces;
using UML2Aksel1.Models;
using UML2Aksel1.Services;


namespace ConsoleMenu.Controllers.MenuItems
{
    public class AddPizzaController
    {
        private IMenuItemRepository _menuItemRepository;
        public MenuItem MenuItem { get; set; }

        public AddPizzaController(string name, double price, string description, MenuType menuType, IMenuItemRepository menuItemRepository)
        {
            MenuItem = new MenuItem(name, price, description, menuType);
            _menuItemRepository = menuItemRepository;
        }

        public void AddPizza()
        {
            if (MenuItem.TheMenuType == MenuType.PIZZECLASSSICHE ||
                MenuItem.TheMenuType == MenuType.PIZZESPECIALI)
            {
                _menuItemRepository.AddMenuItem(MenuItem);
            }
            else
            {
                Console.WriteLine("Pizza not added.");
            }
        }
    }
}


