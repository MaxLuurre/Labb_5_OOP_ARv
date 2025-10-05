using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_5_OOP_ARv
{
    internal class Chihuahua : Dog
    {
        // Unique property
        public string siesta { get; set; }

        // Constructor with default values
        public Chihuahua(string Name = "Fang", string AnimalColour = "Hazel", int AnimalWeight = 16, string AnimalCourage = "Brave", 
            int AnimalAge = 9, string Siesta = "Sleeping all day, every day.") : base(Name, AnimalColour, AnimalWeight, AnimalCourage, AnimalAge, false)
        {
            siesta = Siesta;
        }

        // Unique method
        public void BeingLoud()
        {
            Console.WriteLine($"{name} sure knows how to make alot of noice!");
        }

        //Override for reusability
        public override void MakeSound()
        {
            Console.WriteLine("Yap yap!");
        }
    }
}
