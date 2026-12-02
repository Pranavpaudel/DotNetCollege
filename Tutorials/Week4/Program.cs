// =====================================================================
// WEEK 4 TUTORIAL : Class, Object, Method, Constructor, Enum, Record, Debugging
// (My own objects and fields)
// =====================================================================

public class Week4Tutorial
{
    public static void Main(string[] args)
    {
        ClassAndObject();
        MethodsAndReturnTypes();
        ParameterTypes();
        Constructors();
        EnumExample();
        RecordExample();
        DebuggingExample();
    }

    // =================================================================
    // 1. CLASS, OBJECT & FIELDS
    // =================================================================
    // Class Bike with 3 instance fields (brand, model, cc)
    // and 1 static field (showroomName).
    // =================================================================

    static void ClassAndObject()
    {
        Console.WriteLine("===== 1. Class, Object & Fields =====");

        Bike bike1 = new Bike();
        bike1.brand = "Honda";
        bike1.model = "Shine";
        bike1.cc = 125;

        Bike bike2 = new Bike();
        bike2.brand = "Royal Enfield";
        bike2.model = "Classic 350";
        bike2.cc = 350;

        Bike bike3 = new Bike();
        bike3.brand = "Royal Enfield";
        bike3.model = "Classic 350";
        bike3.cc = 350;

        // Same values, but different objects in memory -> False
        Console.WriteLine("Compare bike: " + (bike2 == bike3));

        Console.WriteLine($"Showroom: {Bike.showroomName}");
        Console.WriteLine($"Bike 1: {bike1.brand}, {bike1.model}, {bike1.cc} cc");
        Console.WriteLine($"Bike 2: {bike2.brand}, {bike2.model}, {bike2.cc} cc");
        Console.WriteLine();
    }

    // =================================================================
    // 2. METHODS & RETURN TYPES
    // =================================================================
    // Class Calculator with:
    // - void PrintTitle()
    // - int Multiply(int num1, int num2)
    // - int Perimeter(int length, int width = 4)  -> optional parameter
    // =================================================================

    static void MethodsAndReturnTypes()
    {
        Console.WriteLine("===== 2. Methods & Return Types =====");

        Calculator calculator = new Calculator();

        calculator.PrintTitle();
        int product = calculator.Multiply(6, 7);
        Console.WriteLine($"Multiply: {product}");

        Console.WriteLine($"Perimeter(10): {calculator.Perimeter(10)}");
        Console.WriteLine($"Perimeter(10, 6): {calculator.Perimeter(10, 6)}");
        Console.WriteLine($"Perimeter(width: 3, length: 9): {calculator.Perimeter(width: 3, length: 9)}");
        Console.WriteLine();
    }

    // =================================================================
    // 3. PARAMETER TYPES (value, ref, out, params)
    // =================================================================
    // Class RewardPractice with:
    // - AddBonusByValue(int points)
    // - AddBonusByRef(ref int points)
    // - GetStudentInfo(out string name, out string course)
    // - TotalBill(params int[] prices) -> returns the sum
    // =================================================================

    static void ParameterTypes()
    {
        Console.WriteLine("===== 3. Parameter Types =====");

        RewardPractice practice = new RewardPractice();

        int points = 50;
        Console.WriteLine($"Start: {points}");

        practice.AddBonusByValue(points);
        Console.WriteLine($"After value: {points}");   // 50 (no change)

        practice.AddBonusByRef(ref points);
        Console.WriteLine($"After ref: {points}");     // 60 (changed)

        practice.GetStudentInfo(out string name, out string course);
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Course: {course}");

        Console.WriteLine($"Bill of 150, 200: Rs. {practice.TotalBill(150, 200)}");
        Console.WriteLine($"Bill of 80, 120, 250, 60: Rs. {practice.TotalBill(80, 120, 250, 60)}");
        Console.WriteLine();
    }

    // =================================================================
    // 4. CONSTRUCTORS
    // =================================================================
    // Class Book with fields title, author and pages.
    // - Default constructor prints a message.
    // - Parameterized constructors set the values.
    // =================================================================

    static void Constructors()
    {
        Console.WriteLine("===== 4. Constructors =====");

        Book book1 = new Book();
        Book book2 = new Book("Muna Madan", "Laxmi Prasad Devkota");
        Book book3 = new Book("Palpasa Cafe", "Narayan Wagle", 250);

        Console.WriteLine($"Book 1: {book1.title}, {book1.author}, {book1.pages} pages");
        Console.WriteLine($"Book 2: {book2.title}, {book2.author}, {book2.pages} pages");
        Console.WriteLine($"Book 3: {book3.title}, {book3.author}, {book3.pages} pages");
        Console.WriteLine();
    }

    // =================================================================
    // 5. ENUM
    // =================================================================
    // Enum AgeGroup with Child, Adult and Senior.
    // Ask the user for age:
    // under 18 -> Child, 18 to 59 -> Adult, 60 and above -> Senior
    // =================================================================

    static void EnumExample()
    {
        Console.WriteLine("===== 5. Enum =====");

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        AgeGroup group;

        if (age < 18)
        {
            group = AgeGroup.Child;
        }
        else if (age < 60)
        {
            group = AgeGroup.Adult;
        }
        else
        {
            group = AgeGroup.Senior;
        }

        Console.WriteLine($"Age group: {group}");
        Console.WriteLine($"Number behind it: {(int)group}");
        Console.WriteLine();
    }

    // =================================================================
    // 6. RECORD
    // =================================================================
    // Record Song(string Title, string Singer).
    // Make song1, make song2 using "with", print song1,
    // then deconstruct song2.
    // =================================================================

    static void RecordExample()
    {
        Console.WriteLine("===== 6. Record =====");

        // Simple record
        Product p1 = new Product("Momo", 150);
        Console.WriteLine(p1.Name);  // Momo
        Console.WriteLine(p1.Price); // 150

        // Record using object initializer
        ProductInfo info = new ProductInfo
        {
            Name = "Chowmein",
            Price = 120
        };
        Console.WriteLine(info.Name);  // Chowmein
        Console.WriteLine(info.Price); // 120

        // Class vs Record comparison
        ProductClass c1 = new ProductClass { Name = "Momo", Price = 150 };
        ProductClass c2 = new ProductClass { Name = "Momo", Price = 150 };
        Console.WriteLine($"Class c1 == c2: {c1 == c2}");   // False

        Product r1 = new Product("Momo", 150);
        Product r2 = new Product("Momo", 150);
        Console.WriteLine($"Record r1 == r2: {r1 == r2}");  // True

        // "with" and deconstruct
        Song song1 = new Song("Resham Firiri", "Folk");
        Song song2 = song1 with { Title = "Kutu Ma Kutu" };

        Console.WriteLine(song1);

        var (title, singer) = song2; // deconstruct
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Singer: {singer}");
        Console.WriteLine();
    }

    // =================================================================
    // 7. DEBUGGING
    // =================================================================
    // Ask the user for 3 match scores and find the average.
    // Put a breakpoint on the average line and check the value.
    // Try 10, 20, 25 -> answer should be 18.33 but we get 18. Why?
    // ANSWER: int / int removes the decimal. FIX: divide by 3.0
    // =================================================================

    static void DebuggingExample()
    {
        Console.WriteLine("===== 7. Debugging =====");

        Console.Write("Enter score 1: ");
        int.TryParse(Console.ReadLine(), out int score1);

        Console.Write("Enter score 2: ");
        int.TryParse(Console.ReadLine(), out int score2);

        Console.Write("Enter score 3: ");
        int.TryParse(Console.ReadLine(), out int score3);

        double wrongAverage = (score1 + score2 + score3) / 3;
        Console.WriteLine($"Wrong average: {wrongAverage}");

        double correctAverage = (score1 + score2 + score3) / 3.0;
        Console.WriteLine($"Correct average: {correctAverage:F2}");
        Console.WriteLine();
    }
}

// =====================================================================
// CLASSES, ENUM AND RECORDS USED ABOVE
// =====================================================================

public class Bike
{
    public string brand = "";
    public string model = "";
    public int cc;

    public static string showroomName = "City Bike Showroom";
}

public class Calculator
{
    public void PrintTitle()
    {
        Console.WriteLine("Welcome to Simple Calculator");
    }

    public int Multiply(int num1, int num2)
    {
        return num1 * num2;
    }

    public int Perimeter(int length, int width = 4)
    {
        return 2 * (length + width);
    }
}

public class RewardPractice
{
    public void AddBonusByValue(int points)
    {
        points = points + 10;
    }

    public void AddBonusByRef(ref int points)
    {
        points = points + 10;
    }

    public void GetStudentInfo(out string name, out string course)
    {
        name = "Pranav";
        course = "BSc (Hons) Computing";
    }

    public int TotalBill(params int[] prices)
    {
        int sum = 0;

        foreach (int price in prices)
        {
            sum = sum + price;
        }

        return sum;
    }
}

public class Book
{
    public string? title;
    public string? author;
    public int pages;

    public Book()
    {
        Console.WriteLine("Default constructor called");
    }

    public Book(string title, string author)
    {
        this.title = title;
        this.author = author;
    }

    public Book(string title, string author, int pages)
    {
        this.title = title;
        this.author = author;
        this.pages = pages;
    }
}

public enum AgeGroup
{
    Child,
    Adult,
    Senior
}

public record Song(string Title, string Singer);

public record Product(string Name, int Price);

public record ProductInfo
{
    public string Name { get; set; } = "";
    public int Price { get; set; }
}

public class ProductClass
{
    public string Name { get; set; } = "";
    public int Price { get; set; }
}