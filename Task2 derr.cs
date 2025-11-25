namespace Workshop5;

public class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }   // Unique field

    public override void DisplayInfo()
    {
        Console.WriteLine($"Motorcycle Brand: {Brand}, Speed: {Speed} km/h, Has Carrier: {HasCarrier}");
    }
}