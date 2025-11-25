namespace Workshop5;

class Bike : Vehicles
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started with a kick/vroom!");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine turned off quietly.");
    }
}