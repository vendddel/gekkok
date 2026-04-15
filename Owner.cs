using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace gekkok
{
    public class Owner
    {
        public List<Gecko> Geckos { get; private set; }
        public string Name { get; private set; }

        public Owner(string Name)
        {
            this.Name = Name;
            Geckos = new();
        }

        public Owner()
        {
            Geckos = new();
        }

        public void ChangeName(string name)
        {
            this.Name = name;
        }

        public void AddGecko(Gecko oneGecko)
        {
            Geckos.Add(oneGecko);
        }

        public int GeckoCount()
        {
            return Geckos.Count;
        }

        public Owner(string Name, List<Gecko> Geckos)
        {
            this.Name = Name;
            this.Geckos = Geckos;
        }

        public Gecko LongestGecko()
        {
            if (Geckos.Count == 0)
            
                return null;
            Gecko LongestGecko = Geckos[0];
            foreach (Gecko item in Geckos)
            {
                if (item.length > LongestGecko.length)
                {
                    LongestGecko = item;
                }
            }
            return LongestGecko;
        }

        public Gecko LightestGecko()
        {
            if (Geckos.Count == 0)

                return null;
            Gecko LightestGecko = Geckos[0];
            foreach (Gecko item in Geckos)
            {
                if (item.weight < LightestGecko.weight)
                {
                    LightestGecko = item;
                }
            }
            return LightestGecko;
        }


        public double AllGeckoLength()
        {
            if (Geckos.Count == 0)

                return 0;
            double allLength = 0;
            foreach (Gecko item in Geckos)
            {
                allLength += item.length;
            }
            return allLength;
        }



        public override string ToString()
        {
            return $"{Name}:\n\n{String.Join("\n",Geckos)}\n";
        }
    }
}
