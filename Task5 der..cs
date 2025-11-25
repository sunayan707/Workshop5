using System.Diagnostics;

namespace Workshop5;

class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop  - Brand: {Brand}, Price: ${Price}");
    }

    // Laptop-specific method
    public void TurnOnBattery()
    {
        Console.WriteLine($"[Laptop] Battery turned on for {Brand} laptop.");
    }
}