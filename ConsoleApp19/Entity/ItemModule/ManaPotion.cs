using ConsoleApp19.Entity.PlayerModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Entity.ItemModule
{
    class ManaPotion : Item
    {
        private int amount;

        public ManaPotion(int healAmount, string name, int price) : base(name, price)
        {
            amount = healAmount;
        }

        public override void Use(Player player)
        {
            player.Mana.IncreaseValue(this.amount);
        }
    }
}
