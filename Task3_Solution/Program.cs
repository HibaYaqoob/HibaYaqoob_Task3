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
        }
    }
}
