namespace Workshop5;

class Carr : Vehicles
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started with a roar!");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped smoothly.");
    }
}