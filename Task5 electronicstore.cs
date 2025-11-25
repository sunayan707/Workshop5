namespace Workshop5;

class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    // Add a device
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"Added: {device.Brand} to the store.");
    }

    // Remove a device
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
            Console.WriteLine($"Removed: {device.Brand} from the store.");
        else
            Console.WriteLine("Device not found in store.");
    }

    // Show all device details + call child-specific methods using downcasting
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n=== All Devices in Store ===");
        if (devices.Count == 0)
        {
            Console.WriteLine("Store is empty.");
            return;
        }

        foreach (ElectronicDevice device in devices)
        {
            // Call the overridden ShowInfo() - Polymorphism
            device.ShowInfo();

            // Downcast to check type and call specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }

            Console.WriteLine(); // Empty line for readability
        }
    }
}