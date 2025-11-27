using ConsoleMenu.Menu;
using System;

namespace ConsoleMenu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserMenu menu = new UserMenu();
            menu.ShowMenu();
        }
    }
}