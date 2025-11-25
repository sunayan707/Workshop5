namespace Workshop5;

public class Car : Vehicle
{
    public int Seats { get; set; }   // Unique field

    public override void DisplayInfo()
    {
        Console.WriteLine($"Car Brand: {Brand}, Speed: {Speed} km/h, Seats: {Seats}");
    }
}