using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace suschEvoolution
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            EvolutionaryBreeding evoBreeding = new EvolutionaryBreeding();
            evoBreeding.Start(5000);
        }
    }
}
