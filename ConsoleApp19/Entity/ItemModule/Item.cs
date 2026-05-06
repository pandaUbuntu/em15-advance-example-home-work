using ConsoleApp19.Entity.PlayerModule;

namespace ConsoleApp19.Entity.ItemModule
{
    public abstract class Item
    {
        protected int id;
        private static int autoInc = 1;
        protected string name;
        protected int price;

        public Item(string name, int price)
        {
            this.id = autoInc++;
            this.name = name;
            this.price = price;
        }

        public int getId() { return id; }

        public abstract void Use(Player player);
    }
}
