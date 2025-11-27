// See https://aka.ms/new-console-template for more information
using UML2Aksel1.Exceptions;
using UML2Aksel1.Models;
using UML2Aksel1.Services;


MenuItemRepository mRepo = new MenuItemRepository();

Console.WriteLine("Count: " + mRepo.Count);
Console.WriteLine("---------------------------GetAll----------------------------------------");
List<MenuItem> getAllM = mRepo.GetAll();
foreach (MenuItem item in getAllM)
Console.WriteLine(item.Name);
Console.WriteLine("-------------------------------AddMenuItem------------------------------------");
MenuItem menuItem = new MenuItem("TEST", 120, "Tomat", MenuType.PIZZESPECIALI);
mRepo.AddMenuItem(menuItem);
Console.WriteLine(menuItem);
Console.WriteLine("-------------------------------GetMenuItemByNo------------------------------------");
MenuItem getM = mRepo.GetMenuItemByNo(3);
Console.WriteLine($"get menu item by No: {getM}");
Console.WriteLine("----------------------------RemoveMenuItem--PrintAllMenuItems-------------------------------------");
mRepo.RemoveMenuItem(4);
mRepo.PrintAllMenuItems();
Console.WriteLine("--------------------------ReturnAllGivenMenuType-----------------------------------------");
List<MenuItem> getMenuType = mRepo.ReturnAllGivenMenuType(MenuType.PIZZESPECIALI);
foreach (MenuItem item in getMenuType)
Console.WriteLine($"Return all given menu type: {item}");
Console.WriteLine("--------------------------------getMenuTypeExpensive-----------------------------------");
List<MenuItem> getMenuTypeExpensive = mRepo.GetMenuTypeExpensive(MenuType.PIZZECLASSSICHE);
foreach (MenuItem item in getMenuTypeExpensive)
Console.WriteLine($"Get most expensive item by menu: {item}");
Console.WriteLine("-------------------------------------------------------------------");
MenuItem getMostExpensivePizza = mRepo.GetMostExpensivePizza();
Console.WriteLine($"Most expensive pizza: {getMostExpensivePizza}");
Console.WriteLine("--------------------------GetMostExpensivePizza-----------------------------------------");
mRepo.PrintMenu();
Console.WriteLine("-------------------------------------------------------------------");
Console.WriteLine();
Console.WriteLine("CRepo:");
Console.WriteLine();
Console.WriteLine("-----------------------------Count--------------------------------------");
CustomerRepository cRepo = new CustomerRepository();
Console.WriteLine("Count: " + cRepo.Count);
Console.WriteLine("-------------------------------------------------------------------");
var getAllC = cRepo.GetAll();
foreach (var item in getAllC)
Console.WriteLine(item.Name);
Console.WriteLine("-------------------------------------------------------------------");
Customer customer = new Customer("Peter", "19191919", "Roskilde");
cRepo.AddCustomer(customer);
cRepo.PrintAllCustomers();
Console.WriteLine("-------------------------------------------------------------------");
var getC = cRepo.GetCustomerByMobile("19191919");
Console.WriteLine($"Get customer by mobile: {getC}");
Console.WriteLine("-------------------------------------------------------------------");
cRepo.RemoveCustomer("12121212");
cRepo.PrintAllCustomers();
Console.WriteLine("-------------------------------------------------------------------");
cRepo.GetClubMembers();
Console.WriteLine("-------------------------------------------------------------------");
var getAddress = cRepo.GetAddress("Roskilde");
foreach (var item in getAddress)
Console.WriteLine($"Get all by address: {item}");
Console.WriteLine("-------------------------------------------------------------------");

Console.WriteLine();
Customer newVIPCustomer = new VIPCustomer("Jens", "20191919", "Roskilde", true, 15);
Console.WriteLine($"New VIP customer: {newVIPCustomer}");
Console.WriteLine("-------------------------------------------------------------------");
Beverage newBeverageCola = new Beverage("Coca cola", 30, "", MenuType.DRIKKELSE, false);
Console.WriteLine($"{newVIPCustomer} \n{newBeverageCola}");
Console.WriteLine("-------------------------------------------------------------------");
Customer customerTest = new Customer("Tina", "21191919", "Roskilde");
Console.WriteLine("Hvis man ændre telefonnummeret fra 21191919 til 19191919 vil der komme en exception");
cRepo.AddCustomer(customerTest);
Console.WriteLine("-------------------------------------------------------------------");
try
{
    mRepo.AddMenuItem(new MenuItem("TEST", 120, "Tomat", MenuType.PIZZESPECIALI));
}
catch (MenuItemNumberExist ex)
{
    Console.WriteLine(ex.Message);
}
Console.WriteLine("-------------------------------------------------------------------");
try
{
    Customer newVIPCustomer2 = new VIPCustomer("Thomas", "50191919", "vej123", true, 30);
}
catch (TooHighDiscountException ex)
{
    Console.WriteLine(ex.Message);
}
Console.WriteLine("-------------------------------------------------------------------");
var infoAbout = CompanyInfo.Instance;
Console.WriteLine($"Info about: {infoAbout}");
Console.WriteLine("-------------------------------------------------------------------");

