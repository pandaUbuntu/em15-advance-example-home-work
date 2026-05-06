using ConsoleApp19.Entity.PlayerModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Entity.ItemModule
{
    class HealthPotion : Item
    {
        private int HealAmount;

        public HealthPotion(int healAmount, string name, int price) : base(name, price)
        {
            HealAmount = healAmount;
        }

        public override void Use(Player player)
        {
            player.Health.IncreaseValue(this.HealAmount);
        }
    }
}
