namespace Workshop5;

// Base class
public class Teacher
{
    // Property for Name
    public string Name { get; set; }

    // Constructor (optional, for easier object creation)
    public Teacher(string name)
    {
        Name = name;
    }

    // Virtual method that can be overridden
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Method that cannot be overridden 
    public virtual void SalaryInfo()
    {
        Console.WriteLine($"Teacher {Name} receives a standard government salary.");
    }
}