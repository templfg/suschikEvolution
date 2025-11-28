using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace suschEvoolution
{
    internal class Backpack
    {
        private int maxWeight;
        private int summWeight;
        private int summPrice;
        private bool isManage;
        private double coefTheft;
        private List<Item> varItems;
        public int MaxWeight
        {
            get { return maxWeight; }
            private set { maxWeight = value; }
        }
        public int SummWeight
        {
            get
            {
                summWeight = VarItems.Where(item => item.Selected).Sum(item => item.Weight);
                return summWeight;
            }
            private set { summWeight = value; }
        }
        public int SummPrice
        {
            get
            {
                summPrice = VarItems.Where(item => item.Selected).Sum(item => item.Price);
                return summPrice;
            }
            private set { summPrice = value; }
        }
        public bool IsManage
        {
            get
            {
                isManage = SummWeight <= MaxWeight;
                return isManage;
            }
            private set { isManage = value; }
        }
        public double CoefTheft
        {
            get
            {
                coefTheft = Convert.ToDouble(SummWeight) / SummPrice;
                return coefTheft;
            }
            private set { coefTheft = value; }
        }
        public List<Item> VarItems
        {
            get { return varItems; }
            set { varItems = value; }
        }
        public Backpack(List<Item> varItems)
        {
            MaxWeight = 9;
            SummPrice = 0;
            SummWeight = 0;
            CoefTheft = 0;
            IsManage = false;
            VarItems = varItems ?? throw new ArgumentNullException(nameof(varItems));
        }
        public Backpack(int maxWeight, List<Item> varItems)
        {
            SummPrice = 0;
            SummWeight = 0;
            CoefTheft = 0;
            IsManage = false;
            MaxWeight = maxWeight;
            VarItems = varItems ?? throw new ArgumentNullException(nameof(varItems));
        }
    }
}
