namespace Workshop5;

abstract class Vehicles
{
    // Abstract methods - must be implemented by derived classes
    public abstract void StartEngine();
    public abstract void StopEngine();

    // Concrete method - has implementation
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}