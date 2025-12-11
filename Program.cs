using System;

namespace CalcWrittenIn13Min
{
    public class Program
    {
        public static void Main()
        { 
            Console.WriteLine("Enter the first number:");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the second number:");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Choose an operation: +, -, *, /");
            string op = Console.ReadLine();

            if (op == "+" || op == "-" || op == "*" || op == "/")
            {
                switch (op)
                {
                    case "+":
                        int sum = num1 + num2;
                        Console.WriteLine($"Result: {sum}");
                        break;
                    case "-":
                        sum = num1 - num2;
                        Console.WriteLine($"Result: {sum}");
                        break;
                    case "*":
                        sum = num1 * num2;
                        Console.WriteLine($"Result: {sum}");
                        break;
                    case "/":
                        if (num2 == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                            Console.ReadKey();  
                        }
                        else
                        {
                            sum = num1 / num2;
                            Console.WriteLine($"Result: {sum}");
                        }
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid operation. Please choose +, -, *, or /.");
            }
            Console.ReadLine();
        }
    }
}
