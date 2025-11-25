namespace Workshop5;
// 1. Abstract class ElectronicDevice
abstract class ElectronicDevice
{
    private string brand;
    private double price;

    // Constructor
    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    // Public properties (Encapsulation)
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    // Abstract method - must be implemented by derived classes
    public abstract void ShowInfo();
}