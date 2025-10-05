using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Labb_5_OOP_ARv
{
    internal class Cat : Animal
    {
        // Unique property
        public string canPurr { get; set; }

        // Constructor with default values
        public Cat(string Name = "Pelle svanslös", string AnimalColour = "Black with white spots", int AnimalWeight = 5, string AnimalCourage = "Cautious",
            int AnimalAge = 7, string CanPurr = "cat goes mbrrrrrr") : base(Name, AnimalColour, AnimalWeight, AnimalCourage, AnimalAge)
        {
            canPurr = CanPurr;
        }

        // Unique method
        public void Hunt()
        {
            Console.WriteLine($"{name} is hunting your toes with fierce determination.");
        }

        //Override for reusability
        public override void MakeSound()
        {
            Console.WriteLine($"{name} is purring contently *Mbrr... mbrr..*");
        }
    }
}
