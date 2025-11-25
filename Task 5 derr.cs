using System.Diagnostics;

namespace Workshop5;

class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone - Brand: {Brand}, Price: ${Price}");
    }

    // Smartphone-specific method
    public void EnableCamera()
    {
        Console.WriteLine($"[Smartphone] Camera enabled on {Brand} phone.");
    }
}