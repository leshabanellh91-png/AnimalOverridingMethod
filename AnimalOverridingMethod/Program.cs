using System;

class Animal
{
    // Virtual method → can be overridden in derived classes
    public virtual void Speak()
    {
        Console.WriteLine("The animal makes a sound.");
    }
}

class Dog : Animal
{
    // Override → provide Dog's own version
    public override void Speak()
    {
        Console.WriteLine("The dog barks.");
    }
}

class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("The cat meows.");
    }
}

class Program
{
    static void Main()
    {
        Animal genericAnimal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        genericAnimal.Speak(); // Base class method
        dog.Speak();           // Overridden by Dog
        cat.Speak();           // Overridden by Cat
    }
}

