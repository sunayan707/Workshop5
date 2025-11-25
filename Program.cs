using System.Reflection;

namespace Workshop5;

class Program
{
    static void Main(string[] args)
    {
        // Task 1

        // Create object of BankAccount
        BankAccount acc = new BankAccount("AC12345", 5000);

        // Show account number
        Console.WriteLine("Account Number: " + acc.AccountNumber);
        Console.WriteLine("Initial Balance: " + acc.Balance);

        // Deposit money
        acc.Deposit(2000);

        // Withdraw money
        acc.Withdraw(1500);

        // Show remaining balance
        Console.WriteLine("Remaining Balance: " + acc.Balance);

        // Task 2
        // Object of Car
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 120;
        car.Seats = 5;

        // Object of Motorcycle
        Motorcycle moto = new Motorcycle();
        moto.Brand = "Yamaha";
        moto.Speed = 90;
        moto.HasCarrier = true;

        // Demonstrating base class reusable methods
        Console.WriteLine("=== Car Info ===");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine("\n=== Motorcycle Info ===");
        moto.Start();
        moto.DisplayInfo();
        moto.Stop();

        // Task 3
        Printer printer = new Printer();

        // Calling Print(string)
        printer.Print("Hello from Printer");

        // Calling Print(int)
        printer.Print(123);

        // Calling Print(string, int)
        printer.Print("Repeated Message", 3);

        //Task3 teacher
        // Create objects of derived classes
        NepaliTeacher nepaliTeacher = new NepaliTeacher("Ram Prasad");
        NepaliTeacher englishTeacher = new NepaliTeacher("John Smith");


        Console.WriteLine($"Name: {nepaliTeacher.Name}");
        nepaliTeacher.Teaching();     // Overridden method
        nepaliTeacher.SalaryInfo();   // Sealed method from base class


        Console.WriteLine($"Name: {englishTeacher.Name}");
        englishTeacher.Teaching();    // Uses base class method (not overridden)
        englishTeacher.SalaryInfo();  // Sealed method from base class

        //Task4
        // Create objects of Car and Bike
        Carr myCar = new Carr();
        Bike myBike = new Bike();


        myCar.Display();         // From base class
        myCar.StartEngine();     // Implemented in Car
        myCar.StopEngine();      // Implemented in Car


        myBike.Display();        // From base class
        myBike.StartEngine();    // Implemented in Bike
        myBike.StopEngine();     // Implemented in Bike

        //Task5
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop dellLaptop = new Laptop("Dell", 1200.00);
        Laptop hpLaptop = new Laptop("HP", 950.50);
        Smartphone iphone = new Smartphone("Apple iPhone 15", 999.99);
        Smartphone samsung = new Smartphone("Samsung Galaxy", 850.00);

        // Add devices to store
        store.AddDevice(dellLaptop);
        store.AddDevice(hpLaptop);
        store.AddDevice(iphone);
        store.AddDevice(samsung);

        // Display all devices with full details and child-specific actions
        store.ShowAllDeviceDetails();
    }

}