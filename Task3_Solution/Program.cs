namespace Task3_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Absolute Difference

            Console.Write("Enter the first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            double num2 = double.Parse(Console.ReadLine());

            double result = num1 - num2;

            Console.WriteLine("Absolate difference: " + Math.Abs(result));

            /////////////////////////////////////////////////////////////////// 

            // Task 2: Power & Root Explorer

            Console.Write("Enter the first number: ");
            double n = double.Parse(Console.ReadLine());

            Console.WriteLine("Square: " + Math.Pow(n, 2));
            Console.WriteLine("Square Root: " + Math.Sqrt(n));

            ////////////////////////////////////////////////////////////////////
            ///

            // Task 3: Name Formate

            Console.Write("Enter your full name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Uppercase: " + name.ToUpper());
            Console.WriteLine("Lowercase: " + name.ToLower());
            Console.WriteLine("Character count: " + name.Length);

            ///////////////////////////////////////////////////////////

            // Task 4:Subscription End Date

            Console.Write("Enter free trial days: ");
            int days = int.Parse(Console.ReadLine());

            DateTime endDate = DateTime.Today.AddDays(days);

            Console.WriteLine("Subscription ends on: " + endDate.ToString("yyyy-MM-dd"));

            /////////////////////////////////////////////////////////////////////////////////

            // Task 5: Grade Rounding System

            Console.Write("Enter your exam score: ");
            double score = double.Parse(Console.ReadLine());

            double roundedScore = Math.Round(score);

            Console.WriteLine("Rounded Score: " + roundedScore);

            if (roundedScore >= 60)
            {
                Console.WriteLine("Result: Pass");
            }
            else
            {
                Console.WriteLine("Result: Fail");
            }

            ////////////////////////////////////////////////////////

            // Task 6: Password Strength Checker


            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            bool isLongEnough = password.Length >= 8;
            bool containsForbidden = password.ToLower().Contains("password");

            if (isLongEnough && !containsForbidden)
            {
                Console.WriteLine("Strong");
            }
            else
            {
                Console.WriteLine("Weak");

                if (!isLongEnough)
                {
                    Console.WriteLine("Reason: Password is too short.");
                }

                if (containsForbidden)
                {
                    Console.WriteLine("Reason: Password contains forbidden word.");
                }
            }

            ////////////////////////////////////////////////////////////////////////////////


            // Task 7: Clean Name Comparator

            Console.Write("Enter first name: ");
            string name1 = Console.ReadLine();

            Console.Write("Enter second name: ");
            string name2 = Console.ReadLine();

            string clean1 = name1.Trim().ToUpper();
            string clean2 = name2.Trim().ToUpper();

            if (clean1 == clean2)
            {
                Console.WriteLine("Match");
            }
            else
            {
                Console.WriteLine("No Match");
            }




        }
    }
}
