namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----
            string userName = "Sita";          // change to your own name
            int luckyNumber = 7;
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");

            Console.WriteLine();

            // ---- Task 2: constants ----
            Circle circle = new Circle();
            Console.WriteLine($"Circle.PI = {Circle.PI}");
            Console.WriteLine($"Area (radius 5)      = {circle.Area(5)}");
            Console.WriteLine($"Perimeter (radius 5) = {circle.Perimeter(5)}");
            // Circle.PI = 3.15;   // CS0131: uncomment to see the error, then comment it out again

            Console.WriteLine();

            // ---- Task 3: data types and type conversion ----
            byte tiny = 200;
            short small = 30000;
            int whole = 123456;
            long big = 9876543210L;
            float decimalSmall = 3.14f;
            double decimalBig = 2.718281828;
            decimal money = 99.99m;
            char letter = 'A';
            bool isStudent = true;

            string numberText = 42.ToString();
            double parsedNumber = double.Parse("3.14");

            Console.WriteLine($"byte    = {tiny}      (type: byte)");
            Console.WriteLine($"short   = {small}     (type: short)");
            Console.WriteLine($"int     = {whole}    (type: int)");
            Console.WriteLine($"long    = {big} (type: long)");
            Console.WriteLine($"float   = {decimalSmall}       (type: float)");
            Console.WriteLine($"double  = {decimalBig}  (type: double)");
            Console.WriteLine($"decimal = {money}      (type: decimal)");
            Console.WriteLine($"char    = {letter}          (type: char)");
            Console.WriteLine($"bool    = {isStudent}       (type: bool)");
            Console.WriteLine($"string  = {numberText}         (42 converted to string)");
            Console.WriteLine($"double  = {parsedNumber}       (\"3.14\" parsed to double)");

            Console.WriteLine();

            // ---- Task 4: arrays and Array methods ----
            int[] numbers = { 42, 7, 19, 3, 88 };

            Console.WriteLine($"Original : {string.Join(", ", numbers)}");

            Array.Sort(numbers);
            Console.WriteLine($"Sorted   : {string.Join(", ", numbers)}");

            Array.Reverse(numbers);
            Console.WriteLine($"Reversed : {string.Join(", ", numbers)}");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"  [{i}] = {numbers[i]}");
            }

            Console.WriteLine($"IndexOf(19)  = {Array.IndexOf(numbers, 19)}");
            Console.WriteLine($"IndexOf(100) = {Array.IndexOf(numbers, 100)}");

            Console.WriteLine();

            // ---- Task 5: DateTime and TimeSpan ----
            DateTime birthDate = new DateTime(2004, 3, 15);   // change to your own birth date
            DateTime today = DateTime.Now;
            TimeSpan ageSpan = today - birthDate;
            int years = (int)(ageSpan.TotalDays / 365.25);

            Console.WriteLine($"Birth date : {birthDate:yyyy-MM-dd}");
            Console.WriteLine($"Today      : {today:yyyy-MM-dd}");
            Console.WriteLine($"Total days : {(int)ageSpan.TotalDays}");
            Console.WriteLine($"Age        : {years} years");
            Console.WriteLine($"Birth + 10 days : {birthDate.AddDays(10):yyyy-MM-dd}");

            Console.WriteLine();

            // ---- Task 6: List<T> and Dictionary<K,V> ----
            List<string> fruits = new() { "Apple", "Mango", "Banana" };

            fruits.Add("Orange");
            fruits.Remove("Mango");

            foreach (string fruit in fruits)
            {
                Console.WriteLine($"  {fruit}");
            }

            Dictionary<int, string> byId = new Dictionary<int, string>
            {
                { 1, "Apple" },
                { 2, "Mango" },
                { 3, "Banana" }
            };

            byId.Add(4, "Orange");

            foreach (KeyValuePair<int, string> pair in byId)
            {
                Console.WriteLine($"  {pair.Key} -> {pair.Value}");
            }
        }
    }
}