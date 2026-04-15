using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gekkok
{
    public class FileManager
    {
        //1 file 1 tulajdonos
        //filenev = tulajdonos neve.csv
        public static Owner ReadFile(string Name) 
        {
            List<Gecko> list = new List<Gecko>();
            try
            {
                
                List<Gecko> geckos = new List<Gecko>();
                foreach (string line in File.ReadAllLines($"{Name}.csv",Encoding.UTF8).Skip(1))
                {
                    string[] temp = line.Split(";");
                    if (temp.Length == 5)
                    {
                        geckos.Add(new Gecko(temp));
                    }
                }
                return new Owner(Name, geckos);

            }
            catch (Exception error)
            {

                Console.WriteLine(error.Message);
                return null;
            }
        }
    }
}
