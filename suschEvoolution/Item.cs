using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace suschEvoolution
{
    internal class Item
    {
        private int price;
        private int weight;
        private bool selected;
        public int Price { get { return price; } set { price = value; } }
        public int Weight { get { return weight; } set { weight = value; } }
        public bool Selected { get { return selected; } set { selected = value; } }
        public Item(int price, int weight)
        {
            Price = price;
            Weight = weight;
        }
        public Item(int price, int weight, bool selected)
        {
            Price = price;
            Weight = weight;
            Selected = selected;
        }
        public Item(Item item)
        {
            Price = item.Price;
            Weight = item.Weight;
            Selected = item.Selected;
        }
        public void RandomSelection()
        {
            Random random = new Random();
            int val = random.Next(0, 1000);
            Selected = val > 500;
        }
    }
}
