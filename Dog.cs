using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_5_OOP_ARv
{
    internal class Dog : Animal
    {
        // Unique property
        public bool canGuard { get; set; }

        // Constructor with default values
        public Dog(string Name = "Fido", string AnimalColour = "Brown", int AnimalWeight = 14, string AnimalCourage = "Brave", int AnimalAge = 11, bool CanGuard = true) 
            : base(Name, AnimalColour, AnimalWeight, AnimalCourage, AnimalAge)
        {
            canGuard = CanGuard;
        }

        // Unique method
        public void WiggleTail()
        {
            Console.WriteLine($"Is {name} excited or scared? Well it wiggle it's tail regardless!");
        }

        //Override for reusability
        public override void MakeSound()
        {
            Console.WriteLine("Ourf ourf!");
        }
    }
}
