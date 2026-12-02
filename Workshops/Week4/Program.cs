// ================= TASK 1: Class, Object & Fields =================
Console.WriteLine("===== Task 1: Class, Object & Fields =====");

Student student1 = new Student();
student1.name = "Pranav Paudel";
student1.rollNumber = 101;
student1.course = "BSc (Hons) Computing";

Student student2 = new Student();
student2.name = "Sita Sharma";
student2.rollNumber = 102;
student2.course = "BIT";

Console.WriteLine($"Student 1 -> Name: {student1.name}, Roll: {student1.rollNumber}, Course: {student1.course}");
Console.WriteLine($"Student 2 -> Name: {student2.name}, Roll: {student2.rollNumber}, Course: {student2.course}");
// Static field is used with the class name
Console.WriteLine($"College (static field): {Student.collegeName}");
Console.WriteLine();

// ================= TASK 2: Methods & Return Types =================
Console.WriteLine("===== Task 2: Methods & Return Types =====");

Calculator calculator = new Calculator();
calculator.PrintWelcome();

int sum = calculator.Add(15, 25);
Console.WriteLine($"Add(15, 25) = {sum}");

int product = calculator.Multiply(6, 7);
Console.WriteLine($"Multiply(6, 7) = {product}");

int productDefault = calculator.Multiply(9); // numTwo uses default value 1
Console.WriteLine($"Multiply(9) [numTwo defaults to 1] = {productDefault}");
Console.WriteLine();

// ================= TASK 3: Parameter Types =================
Console.WriteLine("===== Task 3: Parameter Types =====");

ParameterDemo demo = new ParameterDemo();

// ref: variable must have a value first
int number = 5;
Console.WriteLine($"Before Increase: {number}");
demo.Increase(ref number);
Console.WriteLine($"After Increase (ref): {number}");

// out: variable does not need a value first
demo.GetFullName(out string fullName);
Console.WriteLine($"Full name (out): {fullName}");

// params: pass as many values as you want
Console.WriteLine($"SumAll(1, 2, 3) = {demo.SumAll(1, 2, 3)}");
Console.WriteLine($"SumAll(10, 20, 30, 40, 50) = {demo.SumAll(10, 20, 30, 40, 50)}");
Console.WriteLine($"SumAll() = {demo.SumAll()}");
Console.WriteLine();

// ================= TASK 4: Constructors =================
Console.WriteLine("===== Task 4: Constructors =====");

Player player1 = new Player();                      // default constructor
Player player2 = new Player("ShadowNinja", 12, 85); // parameterized constructor

// player1's fields were never set, so they have default values (empty / 0)
Console.WriteLine($"Player 1 -> Name: {player1.playerName}, Level: {player1.level}, Health: {player1.health}");
Console.WriteLine($"Player 2 -> Name: {player2.playerName}, Level: {player2.level}, Health: {player2.health}");
Console.WriteLine();

// ================= TASK 5: Enums and Records =================
Console.WriteLine("===== Task 5: Enums and Records =====");

Console.Write("Enter a day (e.g. Sunday): ");
string day = Console.ReadLine();

DayType dayType;
if (day == "Friday" || day == "Saturday")
{
    dayType = DayType.Weekend;
}
else
{
    dayType = DayType.Weekday;
}
Console.WriteLine($"It is: {dayType}");

// Record
Book book1 = new Book("Clean Code", "Robert C. Martin", 1500.0);

// 'with' makes a copy with some values changed
Book book2 = book1 with { Title = "The Clean Coder", Price = 1200.0 };

Console.WriteLine($"Book 1: {book1}"); // records print nicely by default

// Split book2 into three variables
var (title, author, price) = book2;
Console.WriteLine($"Book 2 (deconstructed) -> Title: {title}, Author: {author}, Price: {price}");
Console.WriteLine();

// ================= TASK 6: Debugging =================
Console.WriteLine("===== Task 6: Debugging =====");

Console.Write("Enter marks obtained: ");
if (!int.TryParse(Console.ReadLine(), out int marks))
{
    Console.WriteLine("Invalid input");
    return;
}

Console.Write("Enter total marks: ");
if (!int.TryParse(Console.ReadLine(), out int total) || total == 0)
{
    Console.WriteLine("Invalid input");
    return;
}

// BREAKPOINT 1: put a breakpoint on the line below (before calculation)
// Watch: marks = 45, total = 50
double percentage = marks / total * 100;   // BUGGY version from the worksheet
// BREAKPOINT 2: put a breakpoint on the line below (after calculation)
// Watch: percentage = 0 (wrong!)
Console.WriteLine($"Percentage (buggy): {percentage}%");

// WHY IT IS WRONG:
// marks and total are both int, so marks / total is integer division.
// 45 / 50 = 0 (the decimal part is thrown away), then 0 * 100 = 0.

// FIX: turn marks into a double before dividing
double correctPercentage = (double)marks / total * 100;
Console.WriteLine($"Percentage (fixed): {correctPercentage:F2}%");

// Task 5: Enum
enum DayType
{
    Weekday,
    Weekend
}

// Task 5: Record
record Book(string Title, string Author, double Price);

// Task 1: Class, Object & Fields
public class Student
{
    // 3 instance fields: every Student object has its own copy
    public string name;
    public int rollNumber;
    public string course;

    // 1 static field: shared by ALL Student objects (belongs to the class)
    public static string collegeName = "Informatics College Pokhara";
}

// Task 2: Methods & Return Types
public class Calculator
{
    // void: does something, returns nothing
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // returns int because int + int = int
    public int Add(int numOne, int numTwo)
    {
        return numOne + numTwo;
    }

    // numTwo is optional: if the caller leaves it out, it is 1
    public int Multiply(int numOne, int numTwo = 1)
    {
        return numOne * numTwo;
    }
}

// Task 3: Parameter Types
public class ParameterDemo
{
    // ref: the method works on the caller's actual variable,
    // so the change is visible after the method returns.
    // The variable MUST be initialised before calling.
    public void Increase(ref int number)
    {
        number += 10;
    }

    // out: the method MUST assign a value before returning.
    // The caller's variable does NOT need to be initialised first.
    public void GetFullName(out string fullName)
    {
        fullName = "Pranav Paudel";
    }

    // params: accepts any number of int arguments (or an int[])
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }
}

// Task 4: Constructors
public class Player
{
    public string playerName;
    public int level;
    public int health;

    // Default (parameterless) constructor
    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }

    // Parameterized constructor: sets all three fields when the object is created
    public Player(string playerName, int level, int health)
    {
        this.playerName = playerName;
        this.level = level;
        this.health = health;
    }
}
