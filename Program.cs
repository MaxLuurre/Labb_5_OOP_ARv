namespace Labb_5_OOP_ARv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // List to store all animals
            List<Animal> myPets = new List<Animal>();

            // Create animal objects
            Horse horse = new Horse();
            Cat cat = new Cat();
            Dog dog = new Dog();
            German_Shepherd german_Shepherd = new German_Shepherd();
            Chihuahua chihuahua = new Chihuahua();

            // Add animals to the list
            myPets.Add(horse);          // Default name: Balck Beauty
            myPets.Add(cat);            // Default name: Pelle Svanslös
            myPets.Add(dog);            // Default name: Fido
            myPets.Add(german_Shepherd);// Default name: Albert
            myPets.Add(chihuahua);      // Default name: Fang


            // Each animal makes its sound
            foreach (Animal animal in myPets)
            {
                animal.MakeSound();
            }

            Console.WriteLine();

            // Show each animal's unique behavior
            horse.FromTrotToGallop();
            cat.Hunt();
            dog.WiggleTail();
            german_Shepherd.CatchFrisbee();
            chihuahua.BeingLoud();
        }
    }
}
