using ConsoleApp19.Entity.ItemModule;
using ConsoleApp19.Entity.PlayerModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Services
{
    public class Inventory
    {
        private List<Item> items;
        private int maxSlots = 0;

        public Inventory(int maxSlots = 10) {
            this.maxSlots = maxSlots;
            this.items = new List<Item>();
        }

        public void addMaxSlots(int slotsCount)
        {
            if (maxSlots <= 0)
                throw new ArgumentException("Invalid Argument");

            this.maxSlots += slotsCount;
        }

        public bool AddItem(Item item)
        {
            if (items.Count >= maxSlots)
            {
                return false;
            }

            items.Add(item);
            return true;
        }

        public bool RemoveItem(int id)
        {
            return (items.RemoveAll(i => i.getId() == id) == 0) ? false : true;
        }

        public void useItem(int id, Player player)
        {
            Item item = items.Find(i => i.getId() == id);

            if (item == null)
                throw new Exception("Item not exist");

            item.Use(player);
        }
    }
}
