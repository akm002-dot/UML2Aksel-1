using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Data;
using UML2Aksel1.Exceptions;
using UML2Aksel1.Interfaces;
using UML2Aksel1.Models;
using static System.Net.Mime.MediaTypeNames;

namespace UML2Aksel1.Services
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private List<MenuItem> _menuItemList;

        public int Count
        {
            get { return _menuItemList.Count; }
        }

        public MenuItemRepository()
        {
            _menuItemList = new List<MenuItem>();
            _menuItemList = MockData.MenuItemData;
        }

        public List<MenuItem> GetAll()
        {
            return _menuItemList; 
        }
            
        
        public void AddMenuItem(MenuItem menuItem)
        {
            for (int i = 0; i < _menuItemList.Count; i++)
            {
                if(menuItem.Name == _menuItemList[i].Name)
                {
                    throw new MenuItemNumberExist(menuItem.Name);
                }
            }
            _menuItemList.Add(menuItem);
        }
        public MenuItem GetMenuItemByNo(int no)
        //foreach() //while op ++
       
        {
            int i = 0;
            while (_menuItemList.Count > i)
            {
                if (_menuItemList[i].No == no)
                {
                    return _menuItemList[i];
                }
                i++;
            }
            return null;
        }
       
        
    
        public void RemoveMenuItem(int no)
        {
            int i = 0;
            while (_menuItemList.Count > i)
            {
                if (_menuItemList[i].No == no)
                {

                    _menuItemList.RemoveAt(i);
                }
                i++;
            }
        }

        public void PrintAllMenuItems()
        {
            for(int i = 0; _menuItemList.Count > i; i++)
            {
                
                Console.WriteLine(_menuItemList[i]);
            }
            
        }



        //Der skal laves en metode, der returnerer alle af en given menutype(parameter overført menutype).
        public List<MenuItem> ReturnAllGivenMenuType(MenuType givenMenuType)
        {
            List<MenuItem> menuMatch = new List<MenuItem>();
            int i = 0;
            while (_menuItemList.Count > i)
            {
                if (_menuItemList[i].TheMenuType == givenMenuType)
                {
                    menuMatch.Add(_menuItemList[i]);
                }
                i++;
            }
            return menuMatch;
        }




        ////Der skal laves en metode, som kan finde den dyreste menuItem inden for en given menutype (parameter overført). 

        public List<MenuItem> GetMenuTypeExpensive(MenuType givenMenuType)
        {
                List<MenuItem> menuMatch = new List<MenuItem>();
                double highestPrice = 0;
                int i = 0;
                while (_menuItemList.Count > i)
                {
                    if (_menuItemList[i].TheMenuType == givenMenuType &&
                                _menuItemList[i].Price > highestPrice)
                    {
                        highestPrice = _menuItemList[i].Price;
                    }
                    i++;

                }
                i = 0;
                while (i < _menuItemList.Count)
                    
                {
                    if (_menuItemList[i].TheMenuType == givenMenuType && _menuItemList[i].Price == highestPrice)
                    {
                        menuMatch.Add(_menuItemList[i]);
                    }
                    i++;

                }
                return menuMatch;
        }



        ////Der skal laves en metode, der kan finde den dyreste pizza.
        public MenuItem GetMostExpensivePizza()
        {  
            MenuItem mostExpensive = _menuItemList[0];
            for (int i = 0; _menuItemList.Count > i; i++)
            {
                if ((_menuItemList[i].TheMenuType == MenuType.PIZZECLASSSICHE || 
                    _menuItemList[i].TheMenuType == MenuType.PIZZESPECIALI) &&
                    mostExpensive.Price < _menuItemList[i].Price)
                {
                    mostExpensive = _menuItemList[i];
                }
            }
                return mostExpensive;
        }

        ////Der skal laves en metode, som kan udskrive et menukort, hvor de forskellige menuitems præsenteres under deres menutype.
        /// <summary>
        /// 
        public void PrintMenu()
        {
            List<MenuType> menuTypes = new List<MenuType>
            {
                MenuType.SANDWICHES,
                MenuType.BRUCHETTA_CROSTINO,
                MenuType.SALATER,
                MenuType.PIZZECLASSSICHE,
                MenuType.PIZZESPECIALI,
                MenuType.PASTAALFORNO,
                MenuType.TILBEHØR
            };
            
            for (int i = 0; i < menuTypes.Count; i++)
            {
                Console.WriteLine(menuTypes[i]);
                for (int j = 0; j < _menuItemList.Count; j++)
                {
                    if (_menuItemList[j].TheMenuType == menuTypes[i])
                    {
                        Console.WriteLine(_menuItemList[j]);
                    }
                }
            }
            
        }

    }
}
