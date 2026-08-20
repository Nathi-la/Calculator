using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CleanCalculation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayMenu();

            double num1 = GetNumber("PLease enter first number");
            double num2 = GetNumber("Please enter second number");
            string operation = GetOperation();
            double result = Calculate(num1, num2, operation);

            DisplayResult(result);
            Console.ReadLine();
        }

        static void DisplayMenu() //display method
        {
            Console.WriteLine("Basic calculator");
            Console.WriteLine("========================");
            Console.WriteLine("Addition");
            Console.WriteLine("Subtraction");
            Console.WriteLine("Multiplication");
            Console.WriteLine("Division");
            Console.WriteLine();
        }

        static double GetNumber(string message)  //get number method
        {
            Console.WriteLine(message);
            return Convert.ToDouble(Console.ReadLine());
        }

        // method operation
        static string GetOperation() 
        {
            Console.WriteLine("Choose an operation (+, -, *, /): ");
            return Console.ReadLine();  
        }

        //method calculate
        static double Calculate(double num1, double num2, string operation) 
        {
            switch (operation) 
            {
                case "+":
                    return Add(num1, num2);

                case "-":
                    return Subtraction(num1, num2);

                case "*":
                    return Multiplication(num1, num2);

                case "/":
                    return Division(num1, num2);
               default:
                    Console.WriteLine("Invalid operation selected");
                    return 0;



            }
        }

        //Add method
        static double Add(double num1, double num2) 
        {
            return num1 + num2;
        }

        //Subtract method
        static double Subtraction(double num1, double num2) 
        {
            return num1 - num2;
        }

        //Multiplication method
        static double Multiplication(double num1, double num2) 
        {
            return num1 * num2;
        }
        
        //Division
        static double Division(double num1, double num2) 
        {
            if (num2 == 0) 
            {
                Console.WriteLine("error can not divide by zero");

                return 0;
            }
            else
                return num1 / num2;
        }

        //Display result
        static void DisplayResult(double result) 
        {
            Console.WriteLine("========================");
            Console.WriteLine($"Result: {result}");

        }
    }
}
