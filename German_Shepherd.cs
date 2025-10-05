using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_5_OOP_ARv
{
    internal class German_Shepherd : Dog
    {
        // Unique property
        public string gritTeeth { get; set; }

        // Constructor with default values
        public German_Shepherd(string Name = "Albert", string AnimalColour = "Hazel", int AnimalWeight = 16, string AnimalCourage = "Brave", 
            int AnimalAge = 9, string GritTeeth = "It's gritting it's teeth!") : base(Name, AnimalColour, AnimalWeight, AnimalCourage, AnimalAge, true)
        {
            gritTeeth = GritTeeth;
        }

        // Unique method
        public void CatchFrisbee()
        {
            Console.WriteLine($"The {name} gracefully catches the frisbee mid-air!");
        }

        //Override for reusability
        public override void MakeSound()
        {
            Console.WriteLine("Wüff wüff!");
        }
    }
}
