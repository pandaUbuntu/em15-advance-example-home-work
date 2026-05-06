using ConsoleApp19.Common;
using ConsoleApp19.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Entity.PlayerModule
{
    public class Player
    {
        private string name;

        public ChangingValue Health;
        public ChangingValue Mana;
        public ChangingValue Energy;
        public Inventory Inventory;
        //private int maxSlots = 10;

        public Player(string name)
        {
            this.name = name;
            this.Health = new ChangingValue(1000);
            this.Mana = new ChangingValue(200);
            this.Energy = new ChangingValue(200);

            this.Inventory = new Inventory(12);
        }

        public string getName()
        {
            return name;
        }

        public void useItem(int id)
        {
            this.Inventory.useItem(id, this);
        }
    }
}
