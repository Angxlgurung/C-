namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            Student student1 = new Student();
student1.Name = "Angel";
student1.Age = 20;
student1.Course = "Computing";

Student student2 = new Student();
student2.Name = "Muskan";
student2.Age = 21;
student2.Course = "Business";
Student.StudentCount = 2;   // accessed through the class, not an object

Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
Console.WriteLine("----------------------------------------");

Calculator calc = new Calculator();
calc.PrintWelcome();

int sum = calc.Add(7, 3);
Console.WriteLine($"Add(7, 3): {sum}");
Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");   // uses default num2 = 1
Console.WriteLine("----------------------------------------");

ParameterDemo demo = new ParameterDemo();

int score = 5;
demo.Increase(ref score);               // ref keyword required at the call
Console.WriteLine($"Score after Increase(ref): {score}");

demo.GetFullName(out string fullName);  // out keyword required at the call
Console.WriteLine($"Full name from out: {fullName}");

Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
Console.WriteLine("----------------------------------------");

Player defaultPlayer = new Player();
Player configuredPlayer = new Player("Angel", 3, 100);

Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
Console.WriteLine("----------------------------------------");

Console.Write("Enter a day (e.g. Sunday): ");
string? dayInput = Console.ReadLine();
string day = dayInput?.Trim() ?? "";

DayType dayType =
    day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
    day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
        ? DayType.Weekend
        : DayType.Weekday;

Console.WriteLine($"It is: {dayType}");

Book firstBook = new Book("Fantastic Beasts and Where To Find Them", "J.K. Rowling", 14.99);
Book secondBook = firstBook with
{
    Title = "Harry Potter and the Sorcerer's Stone",
    Price = 19.99
};

Console.WriteLine($"First book: {firstBook}");
Console.WriteLine($"Second book: {secondBook}");

(string title, string author, double price) = secondBook;
Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
Console.WriteLine("----------------------------------------");

int marks = ReadNumber("Enter marks: ");
int total = ReadNumber("Enter total: ");

if (total == 0)
{
    Console.WriteLine("Total must be greater than zero.");
}
else
{
    double buggyPercentage = marks / total * 100;          // BUG: integer division first
    double correctPercentage = (double)marks / total * 100;

    Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
    Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
    Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
}
Console.WriteLine("----------------------------------------");

static int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}

        }
    }
}