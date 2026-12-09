namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
         string name = "Angel Gurung";
         string address = "Industrial Area";
         string contactNumber = "9828667469";
         string email = "Angelgurung2063@gmail.com";
         string college = "Informatics College";
         string course = "BIT";
         int yearOfStudy = 2023;

            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");

            MotivationalQuote quote = new MotivationalQuote("Success is the sum of small efforts repeated daily.");
            quote.PrintQuote();
        }
    }
}