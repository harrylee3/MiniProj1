using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProj1
{
    internal class CharacterInfo
    {
        private string name;
        public string Name { 
            get { return name; }

            set { if (value == null)
                {
                    Console.WriteLine("MUST ENTER A NAME!!");
                }
                else
                {
                    name = value;
                }
                ; } 
        }
        public string Job { get; set; }
        public int YearsExp { get; set; }
        public double Salary { get; set; }
        public string[] Locations { get; set; }
    }
}
