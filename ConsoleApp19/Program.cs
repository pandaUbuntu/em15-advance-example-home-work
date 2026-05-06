using ConsoleApp19.Entity.ItemModule;
using ConsoleApp19.Entity.PlayerModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player("Мамкин Переможець");

            player.Inventory.AddItem(new HealthPotion(50, "Hp Potion", 100));

            player.useItem(1);

        }
    }
}
