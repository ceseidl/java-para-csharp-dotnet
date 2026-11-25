class Animal
{
    public string Speak() => "...";
}

class Dog : Animal
{
    public string Speak() => "Woof";
}

class Program
{
    static void Main()
    {
        Animal pet = new Dog();
        Console.WriteLine(pet.Speak());
    }
}

