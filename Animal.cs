using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Labb_5_OOP_ARv
{
    //Base class: Animal
    internal class Animal
    {
        // Common properties shared by all animals
        public string? name { get; set; } = "Species X";
        public string? colour { get; set; } = "Octarine";
        public int weight { get; set; } = 69420;
        public string? courage { get; set; } = "Courage is being scared to death…and saddling up anyway.";
        public int age { get; set; } = 1337;

        // Constructor with default values
        public Animal(string Name, string AnimalColour, int AnimalWeight, string AnimalCourage, int AnimalAge)
        {
            name = Name;
            colour = AnimalColour;
            weight = AnimalWeight;
            courage = AnimalCourage;
            age = AnimalAge;
        }
        // Common method: for eating, sleeping moving about and ofcourse make sound. I didnt really en up using most of these methods other than MakeSound() but here they are none-the-less..
        public virtual void Eat()
        {
            Console.WriteLine($"The {name} is eating.");
        }

        public virtual void Sleep()
        {
            Console.WriteLine($"the {name} is sleeping.");
        }

        public virtual void Move()
        {
            Console.WriteLine($"the {name} is moving around.");
        }
        //virtual method: sound(overridden by subclasses)
        public virtual void MakeSound()
        {
            Console.WriteLine("*Animal Noise*");
        }
        
        
        
    }
}
