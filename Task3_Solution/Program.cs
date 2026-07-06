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



            //////////////////////////////////////////////////////////////////////////

            // Task 8: Membership Expiry Checker

            try
            {
                Console.Write("Enter membership start date (e.g. 2026-01-10): ");
                DateTime startDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Enter number of membership days: ");
                int Days = int.Parse(Console.ReadLine());

                DateTime expiryDate = startDate.AddDays(Days);

                Console.WriteLine("Expiry Date: " + expiryDate.ToString("yyyy-MM-dd"));

                if (DateTime.Today <= expiryDate)
                {
                    Console.WriteLine("Status: Active");
                }
                else
                {
                    Console.WriteLine("Status: Expired");
                }
            }
            catch
            {
                Console.WriteLine("Invalid input. Please enter a correct date and number.");
            }


            ///////////////////////////////////////////////////////////////////////////////////

            // Task 9: Round Up / Round Down Explorer

            Console.Write("Enter a decimal number: ");
            double num = double.Parse(Console.ReadLine());

            double rounded = Math.Round(num);
            double roundedUp = Math.Ceiling(num);
            double roundedDown = Math.Floor(num);

            Console.WriteLine("Rounded (nearest): " + rounded);
            Console.WriteLine("Rounded Up: " + roundedUp);
            Console.WriteLine("Rounded Down: " + roundedDown);


            ////////////////////////////////////////////////////////////////

            // Task 10: Word Position Finder

            Console.Write("Enter a full sentence: ");
            string sentence = Console.ReadLine();

            Console.Write("Enter a word to search: ");
            string word = Console.ReadLine();

            int firstIndex = sentence.IndexOf(word);
            int lastIndex = sentence.LastIndexOf(word);

            if (firstIndex == -1)
            {
                Console.WriteLine("Word not found in the sentence.");
            }
            else
            {
                Console.WriteLine("First occurrence position: " + firstIndex);
                Console.WriteLine("Last occurrence position: " + lastIndex);
            }


            ///////////////////////////////////////////////////////////////////


            // Task 11: One-Time Password (OTP) Generator

            Random random = new Random();
            int otp = random.Next(1000, 10000);

            Console.WriteLine("Your OTP is: " + otp);

            int attempts = 0;
            bool verified = false;

            while (attempts < 3 && !verified)
            {
                try
                {
                    Console.Write("Enter the OTP: ");
                    int userOtp = int.Parse(Console.ReadLine());

                    if (userOtp == otp)
                    {
                        Console.WriteLine("Verified");
                        verified = true;
                    }
                    else
                    {
                        attempts++;
                        Console.WriteLine("Incorrect OTP.");
                    }
                }
                catch
                {
                    attempts++;
                    Console.WriteLine("Invalid input. Numbers only.");
                }
            }

            if (!verified)
            {
                Console.WriteLine("Verification Failed");
            }



            /////////////////////////////////////////////////////////////////////////////


            // Task 12: Birthday Insights

            try
            {
                Console.Write("Enter your date of birth (yyyy-MM-dd): ");
                DateTime birthDate = DateTime.Parse(Console.ReadLine());

                DateTime today = DateTime.Today;

                int age = today.Year - birthDate.Year;

                if (today.Month < birthDate.Month ||
                   (today.Month == birthDate.Month && today.Day < birthDate.Day))
                {
                    age--;
                }

                Console.WriteLine("Age: " + age + " years");
                Console.WriteLine("Day of Birth: " + birthDate.DayOfWeek);
            }
            catch
            {
                Console.WriteLine("Invalid date format.");
            }



        }
    }
}
