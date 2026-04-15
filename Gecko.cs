using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gekkok
{
    public class Gecko
    {
        public string species { get; set; }
        public string name { get; set; }
        public double length { get; set; }
        public int weight { get; set; }
        public string gender { get; set; }


        public Gecko(string species, string name, double length, int weight, string gender)
        {
            this.species = species;
            this.name = name;
            this.length = length;
            this.weight = weight;
            this.gender = gender;
        }
        public Gecko(string[] data)
        {
            this.species = data[0];
            this.name = data[1];
            this.length = double.Parse(data[2].Replace('.',','));
            this.weight = int.Parse(data[3]);
            this.gender = data[4];
        }






        public override string ToString()
        {
            return $"{name} - {species} - {length}cm - {weight}g - Sex: {gender}";
        }
    }
}
