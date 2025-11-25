using System.Xml.Linq;

namespace Workshop5;

public class NepaliTeacher : Teacher
{
    public NepaliTeacher(string name) : base(name)
    {
    }

    // Override the Teaching method
    public override void Teaching()
    {
        Console.WriteLine($"Nepali Teacher {Name} teaches in Nepali language.");
    }
    public sealed override void SalaryInfo()
    {
        Console.WriteLine($"Teacher {Name} receives a standard government salary.");
    }
}