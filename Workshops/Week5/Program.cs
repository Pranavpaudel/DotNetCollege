// ===== TASK 1: ENCAPSULATION =====
Console.WriteLine("===== TASK 1 =====");
BankAccount account = new BankAccount("ACC-1001", 5000);
Console.WriteLine("Account Number: " + account.AccountNumber);
account.Deposit(2000);
account.Withdraw(1500);
Console.WriteLine("Remaining Balance: " + account.Balance);

// ===== TASK 2: INHERITANCE =====
Console.WriteLine("\n===== TASK 2 =====");
Car car = new Car("Toyota", 180, 5);
car.Start();
car.DisplayInfo();
car.Stop();

Motorcycle motorcycle = new Motorcycle("Yamaha", 150, true);
motorcycle.Start();
motorcycle.DisplayInfo();
motorcycle.Stop();

// ===== TASK 3: POLYMORPHISM =====
Console.WriteLine("\n===== TASK 3 =====");
Printer printer = new Printer();
printer.Print("Hello");
printer.Print(10);
printer.Print("Hi", 3);

NepaliTeacher nepaliTeacher = new NepaliTeacher();
nepaliTeacher.Name = "Ram";
nepaliTeacher.Teaching();
nepaliTeacher.SalaryInfo();

EnglishTeacher englishTeacher = new EnglishTeacher();
englishTeacher.Name = "John";
englishTeacher.Teaching();
englishTeacher.SalaryInfo();

// ===== TASK 4: ABSTRACTION =====
Console.WriteLine("\n===== TASK 4 =====");
Car2 car2 = new Car2();
car2.Display();
car2.StartEngine();
car2.StopEngine();

Bike bike = new Bike();
bike.Display();
bike.StartEngine();
bike.StopEngine();

// ===== TASK 5: OOP =====
Console.WriteLine("\n===== TASK 5 =====");
ElectronicsStore store = new ElectronicsStore();
Laptop laptop = new Laptop("Dell", 95000);
Smartphone phone = new Smartphone("Samsung", 60000);
store.AddDevice(laptop);
store.AddDevice(phone);
store.ShowAllDeviceDetails();


// ---------------- TASK 1 CLASSES ----------------
class BankAccount
{
    private string accountNumber;
    private double balance;

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
            else
                Console.WriteLine("Balance cannot be negative or zero.");
        }
    }

    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance = balance + amount;
            Console.WriteLine("Deposited: " + amount);
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount < balance)
        {
            Balance = balance - amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount.");
        }
    }
}

// ---------------- TASK 2 CLASSES ----------------
class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public void Start()
    {
        Console.WriteLine(Brand + " started.");
    }

    public void Stop()
    {
        Console.WriteLine(Brand + " stopped.");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand: " + Brand + ", Speed: " + Speed);
    }
}

class Car : Vehicle
{
    public int Seats;

    public Car(string brand, int speed, int seats) : base(brand, speed)
    {
        Seats = seats;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Seats: " + Seats);
    }
}

class Motorcycle : Vehicle
{
    public bool HasCarrier;

    public Motorcycle(string brand, int speed, bool hasCarrier) : base(brand, speed)
    {
        HasCarrier = hasCarrier;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Has Carrier: " + HasCarrier);
    }
}

// ---------------- TASK 3 CLASSES ----------------
class Printer
{
    public void Print(string message)
    {
        Console.WriteLine(message);
    }

    public void Print(int number)
    {
        Console.WriteLine(number);
    }

    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}

class Teacher
{
    public string Name { get; set; } = "";

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // not virtual, so it cannot be overridden
    public void SalaryInfo()
    {
        Console.WriteLine(Name + " gets salary every month.");
    }
}

class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali");
    }
}

class EnglishTeacher : Teacher
{
    // no override needed
}

// ---------------- TASK 4 CLASSES ----------------
// Named Vehicle2 and Car2 because Vehicle and Car are already used in Task 2
abstract class Vehicle2
{
    public abstract void StartEngine();
    public abstract void StopEngine();

    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

class Car2 : Vehicle2
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}

class Bike : Vehicle2
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped.");
    }
}

// ---------------- TASK 5 CLASSES ----------------
abstract class ElectronicDevice
{
    private string brand;
    private double price;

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

    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    public abstract void ShowInfo();
}

class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery turned on.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Laptop - Brand: " + Brand + ", Price: " + Price);
    }
}

class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone - Brand: " + Brand + ", Price: " + Price);
    }
}

class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
    }

    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();

            // downcasting
            if (device is Laptop)
            {
                Laptop l = (Laptop)device;
                l.TurnOnBattery();
            }
            else if (device is Smartphone)
            {
                Smartphone s = (Smartphone)device;
                s.EnableCamera();
            }
        }
    }
}