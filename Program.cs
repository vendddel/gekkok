namespace gekkok
{
    internal class Program
    {
        static void Main(string[] args)
        {   //fajl megkeresese
            string[] names = Directory.GetFiles("./","*.csv");
            //lista a tulajdonoskonak
            List<Owner> owners = new();
            //ciklus az osszues fajlhoz
            foreach (string item in names)
            {
                string name = item.Substring(2, item.Length - 4-2);
                owners.Add(FileManager.ReadFile(name));
                Console.WriteLine(name);
            }


            Console.WriteLine(owners.Count);
            Console.WriteLine(String.Join('\n',owners));


            int count = 0;
            foreach (Owner item in owners)
            {
                count += item.GeckoCount();
            }
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine($"Összesen {count}db állat van.");
            Console.WriteLine("------------------------------------------------------------------------------");


            Gecko LongestGecko = owners[0].Geckos[0];
            foreach (Owner item in owners)
            {
                if (LongestGecko.length < item.LongestGecko().length)
                {
                    LongestGecko = item.LongestGecko();
                }
            }
            Console.WriteLine($"Leghosszabb gekkó: {LongestGecko}");
            Console.WriteLine("------------------------------------------------------------------------------");
            //kinek van a leghosszabb gekkoja

            foreach (Owner item in owners)
            {
                if (item.Geckos.Contains(LongestGecko))
                {
                    Console.WriteLine($"A leghosszabb gekko tulajdonosa: {item.Name}");
                    break;
                }
            }
            Console.WriteLine("------------------------------------------------------------------------------");

            //legkonnyebb geko

            Gecko LightestGecko = owners[0].Geckos[0];
            foreach (Owner item in owners)
            {
                if (LightestGecko.weight > item.LightestGecko().weight)
                {
                    LightestGecko = item.LightestGecko();
                }
            }
            Console.WriteLine($"Legkönnyebb gekkó: {LightestGecko}");
            Console.WriteLine("------------------------------------------------------------------------------");
            //atlag suly
            double allWeight = 0;
            foreach (Owner item in owners)
            {
                foreach (Gecko gecko in item.Geckos)
                {
                    allWeight += gecko.weight;
                }
            }
            double avgWeight = allWeight / count;


            //atlag hossz
            double allGeckoLength = 0;
            foreach (Owner item in owners)
            {
                allGeckoLength += item.AllGeckoLength();
            }
            Console.WriteLine($"avg length: {allGeckoLength/count}");
        }
    }
}
