using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Choose the operation (+, -, *, /): ");
        char op = Console.ReadKey().KeyChar;
        Console.WriteLine(); // Move to next line

        switch (op)
        {
            case '+':
                Console.WriteLine("The result is " + (num1 + num2));
                break;

            case '-':
                Console.WriteLine("The result is " + (num1 - num2));
                break;

            case '*':
                Console.WriteLine("The result is " + (num1 * num2));
                break;

            case '/':
                if (num2 == 0)
                {
                    Console.WriteLine("Cannot divide by zero.");
                }
                else
                {
                    Console.WriteLine("The result is " + (num1 / num2));
                }
                break;

            default:
                Console.WriteLine("Invalid operation.");
                break;
        }
    }
}
