namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 6 here, in this order.
            // ---- Task 1 ----
            // Student student1 = new Student();
            // student1.Name = "Amina";
            // student1.Age = 20;
            // student1.Course = "Computing";

            // Student student2 = new Student();       // try new() here as well
            // student2.Name = "Ravi";
            // student2.Age = 21;
            // student2.Course = "Business";

            // Student.StudentCount = 2;               // accessed through the class, not an object

            // Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            // Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            // Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
            // Console.WriteLine();

            // // ---- Task 2 ----
            // Calculator cal = new Calculator();
            // cal.PrintWelcome();

            // int sum = cal.Add(7, 3);
            // Console.WriteLine("Add(7,3): " + sum);
            // Console.WriteLine("Multiply(6,4): " + cal.Multiply(6, 4));
            // Console.WriteLine("Multiply(6): " + cal.Multiply(6));
            // Console.WriteLine();

            // // Task 3
            // ParameterDemo demo = new ParameterDemo();

            // int score = 5;
            // demo.Increase(ref score);
            // Console.WriteLine($"Score after Increase(ref): {score}");

            // demo.GetFullName(out string fullName);
            // Console.WriteLine($"Full name from out: {fullName}");

            // Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
            // Console.WriteLine(demo.SumAll());
            // Console.WriteLine();

            // // Task 4
            // Player defaultPlayer = new Player();
            // Player configuredPlayer = new Player("Amina", 3, 100);

            // Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
            // Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
            // Console.WriteLine();

            // // Task 5
            // Console.Write("Enter a day (e.g. Sunday): ");
            // string? dayInput = Console.ReadLine();
            // string day = dayInput?.Trim() ?? "";

            // DayType dayType =
            //     day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            //     day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
            //         ? DayType.Weekend
            //         : DayType.Weekday;

            // Console.WriteLine($"It is: {dayType}");

            // Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            // Book secondBook = firstBook with
            // {
            //     Title = "The Lord of the Rings",
            //     Price = 19.99
            // };

            // Console.WriteLine($"First book: {firstBook}");
            // Console.WriteLine($"Second book: {secondBook}");

            // (string title, string author, double price) = secondBook;
            // Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            // Console.WriteLine();

            // Task 6
            int marks = ReadNumber("Enter marks: ");
            int total = ReadNumber("Enter total: ");

            if (total == 0)
            {
                Console.WriteLine("Total must be greater than zero.");
            }
            else
            {
                double buggyPercentage = marks / total * 100;     // this multiplies two integer values and tries to store it in a double. when calculating "85/100 * 100", 85/100 gives 0.85 but since they are integers, it returns 0. and 0 * 100 is 0.     
                double correctPercentage = (double)marks / total * 100; // this correctly calculates the percentage since the variables are casted to double before calculating, which sucessfully considers the 0.85 and return 85%.

                Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
                Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
                Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
            }
            Console.WriteLine();
            Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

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

            // Task 7
            // Option A: How Constructors Help Software Development
            // A constructor is a special method that runs automatically whenver an object is created. The main purpose of this method is to initilize an object's fields and properties making it ready to use. constructors helps improve code reliability by demanding important values during object creation. this reduces chances of incorrect/unexpected object. they also help set default values if it is not given while initilization. constructurs are basically a logic written for initilization in one place for reuse.
            // Constructors are useful in many real-world applications. for example a BankAccount constructor can require an account holder's name and opening balance while rejecting negative balances. An HttpRequest constructor can require a URL and HTTP method while assigning default headers if none are provided. Similarly a GameCharacter constructor can initialize a character with a name, level and starting health, ensuring that the character is ready for gameplay. In conclusion constructors help developers create properly initialized objects and reduce errors in the program.
        }
    }
}