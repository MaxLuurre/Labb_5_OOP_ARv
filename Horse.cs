using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Labb_5_OOP_ARv
{
    //subclass Horse
    internal class Horse : Animal
    {
        // Unique property
        public string beingSkittish { get; set; }

        // Constructor with default values
        public Horse(string Name = "Black beauty", string AnimalColour = "Svart", int AnimalWeight = 600, string AnimalCourage = "Skittish",
            int AnimalAge = 12, string BeingSkittish = "Flight rather than fight, ey?") : base(Name, AnimalColour, AnimalWeight, AnimalCourage, AnimalAge)
        {
            beingSkittish = BeingSkittish;
        }

        // Unique method
        public void FromTrotToGallop()
        {
            Console.WriteLine($"{name} sets off in a might gallop");
        }

        //Override for reusability
        public override void MakeSound()
        {
            Console.WriteLine($"{name} neighs!");
        }
    }
}
