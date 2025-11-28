using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace suschEvoolution
{
    internal class EvolutionaryBreeding
    {
        private List<Item> varItems;
        private int coefGen;
        private int maxGenerationPull;
        public EvolutionaryBreeding()
        {
            this.varItems = new List<Item>()
            {
                new Item(4,3),
                new Item(7,7),
                new Item(5,4),
                new Item(1,1),
                new Item(4,5),
                new Item(3,4),
                new Item(5,2),
                new Item(1,3),
            };
            this.coefGen = 4;
            this.maxGenerationPull = varItems.Count * coefGen;
        }
        public EvolutionaryBreeding(List<Item> basicItems, int coefGen)
        {
            this.varItems = basicItems;
            this.coefGen = coefGen;
            this.maxGenerationPull = basicItems.Count * coefGen;
        }

        private Backpack DoMutaion (Backpack backpack)
        {
            Random random = new Random();

            for (int i = 0; i < backpack.VarItems.Count; i++)
            {
                int val = random.Next(0, varItems.Count * 100);

                if (val > 250 && val < 300)
                {
                    backpack.VarItems[i].Selected = !backpack.VarItems[i].Selected;
                }
            }

            return backpack;
        }

        private List<Backpack> Swap2Lists(int start, int end, Backpack backpack1, Backpack backpack2)
        {
            List<Backpack> selection = new List<Backpack>() { backpack1, backpack2 };
            Backpack backpack1new = backpack1;
            Backpack backpack2new = backpack2;

            for (int i = start; i < end; i++)
            {
                var itemb1 = backpack1new.VarItems[i];
                var itemb2 = backpack2new.VarItems[i];
                backpack1new.VarItems[i] = new(itemb1);
                backpack2new.VarItems[i] = new(itemb2);
            }

            selection.AddRange(new List<Backpack>() { DoMutaion(backpack1new), DoMutaion(backpack2new) });
            return selection;
        }

        private List<Backpack> DoCrossBreeding( Backpack backpack1, Backpack backpack2)
        {
            Random random = new Random();
            List<int> intervals = new List<int>() { 0, random.Next(1, backpack1.VarItems.Count - coefGen) };
            List<Backpack> selection = new List<Backpack>();

            for (int i = 1; i < coefGen; i++)
            {
                selection.Concat(Swap2Lists(intervals[i - 1], intervals[i], backpack1, backpack2));
                intervals.Add(random.Next(intervals[i], backpack1.VarItems.Count - (coefGen - i)));
            }

            return selection;
        }

        private List<Backpack> DoParentSelect(List<Backpack> backpacks)
        {
            List<Backpack> selection = new List<Backpack>();

            for (int i = 0; i < maxGenerationPull / 2; i++)
            {
                int half = backpacks.Count / 2;
                selection.Concat(DoCrossBreeding(backpacks[i], backpacks[half + i]));
            }

            return backpacks;
        }

        private List<Backpack> DoStartSelection()
        {
            Random random = new Random();
            List<Backpack> selection = new List<Backpack>();

            for (int i = 0; i < maxGenerationPull; i++)
            {
                List<Item> edition = new(varItems);
                foreach (Item item in edition)
                {
                    item.RandomSelection();
                }
                selection.Add(new Backpack(edition));
            }
            return selection;
        }

        private List<Backpack> DoSelection(List<Backpack> backpacks)
        {
            List<Backpack> newbackpacks = backpacks.
                OrderByDescending(x => x.IsManage).
                ThenByDescending(x => x.SummPrice).
                ThenBy(x => x.SummWeight).
                Take(maxGenerationPull).ToList();

            return newbackpacks;
        }

        private void Select(List<Backpack> backpacks)
        {
            int i = backpacks.Count + 1;
            backpacks.Reverse();
            foreach (Backpack backpack in backpacks)
            {
                i--;
                Console.WriteLine($"{i}) Коэф Вора - {backpack.CoefTheft}, " +
                    $"Норм Вес - {backpack.IsManage}, " +
                    $"Вес - {backpack.SummWeight}, " +
                    $"Цена - {backpack.SummPrice}");

                foreach (var item in backpack.VarItems)
                {
                    Console.Write(item.Selected + ", ");
                }
                Console.WriteLine();
                Console.WriteLine();
            }
        }

        public void Start(int iterations)
        {
            List<Backpack> backpacks = DoStartSelection();
            for (int i = 0; i < iterations; i++)
            {
                backpacks = DoSelection(backpacks);
                backpacks = DoParentSelect(backpacks);
            }
            backpacks = DoSelection(backpacks);
            Select(backpacks);
        }
    }
}
