using ConsoleMenu.Controllers.Customers;
using ConsoleMenu.Controllers.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UML2Aksel1.Exceptions;
using UML2Aksel1.Models;
using UML2Aksel1.Services;

namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        private static string mainMenuChoices = "\t1.Vis Pizzamenu\n\t2.Vis Kunder\n\t3.Add Customer\n\t4.Add Pizza\n\tQ.Afslut\n\n\tIndtast valg:";

        private CustomerRepository _customerRepository = new CustomerRepository();
        private MenuItemRepository _menuItemRepository = new MenuItemRepository();
        private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }
        public void ShowMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        Console.WriteLine("Valg 1");
                        ShowMenuItemController showMenuItemController = new ShowMenuItemController(_menuItemRepository);
                        showMenuItemController.ShowAllMenuItems();
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("Valg 2");
                        _customerRepository.PrintAllCustomers();
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.WriteLine("Valg 3");
                        Console.WriteLine("Indlæs navn:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Indlæs mobil nr:");
                        string mobile = Console.ReadLine();
                        Console.WriteLine("Indlæs adresse:");
                        string address = Console.ReadLine();
                        Console.WriteLine("Vil du være clubmember y/n");
                        string clubMemberString = Console.ReadLine().ToLower();
                        bool isClubMember = (clubMemberString[0] == 'y') ? true : false;
                        AddCustomerController addMenuItemController = new AddCustomerController(name, mobile, address, isClubMember, _customerRepository);
                        addMenuItemController.AddCustomer();
                        break;
                    case "4":
                        Console.WriteLine("Valg 4");
                        Console.WriteLine("Indlæs name:");
                        string name1 = Console.ReadLine();
                        Console.WriteLine("Indlæs price:");
                        double price = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Indlæs description:");
                        string description = Console.ReadLine();
                        Console.WriteLine("Indlæs Menu Type (PIZZECLASSSICHE eller PIZZESPECIALI):");
                        string menuType = Console.ReadLine();
                        MenuType menuTypeEnum;
                        switch(menuType) 
                        {
                            case "PIZZESPECIALI":
                                menuTypeEnum = MenuType.PIZZESPECIALI;
                                break;
                            case "PIZZECLASSSICHE":
                            default:
                                menuTypeEnum = MenuType.PIZZECLASSSICHE;
                                break;
                        }
                        try
                        {
                            AddPizzaController addMenuItemPizzaController = new AddPizzaController(name1, price, description, menuTypeEnum, _menuItemRepository);
                            addMenuItemPizzaController.AddPizza();
                        }
                        catch (MenuItemNumberExist ex)
                        { 
                            Console.WriteLine(ex.Message); 
                        }
                        catch (Exception ex) 
                        {
                            Console.WriteLine("Fejl:" + ex.Message); 
                        }
  
                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..4 eller q for afslut");
                        break;
                }
                theChoice = ReadChoice(mainMenuChoices);
            }
        }

    }

}