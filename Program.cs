using System;
namespace MathAppAssignment
{
    class Program // Added a valid identifier 'Program' for the class  
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Briscoe Lane Academy");
            Console.WriteLine("Math Classwork");

            // Receive input from user
            Console.WriteLine("Please enter a number");
             string input = Console.ReadLine();

            ////convert input to long
            //long usernum = 50;

            //long sum = long.Parse(input) * usernum;
            //Console.WriteLine("The result is: " + sum);

            //Additional operation using long data type 
            //long userA = 25;
            //long totalA = long.Parse(input) + userA;
            //Console.WriteLine("Result is: " + totalA);


            //Division using float data type
            // float userValue = 12.5f;
            //  float totalValue = float.Parse(input) / userValue;
            // Console.WriteLine("Result is: " + totalValue);

            //Boolean Operations 
            //decimal number = decimal.Parse(input);
            //bool isGreater = number > 50;
            //Console.WriteLine("Is the number greater than 50? " + isGreater);

            // Modulus Operation
            int userMod = 7;
            int totalMod = int.Parse(input) % userMod;
            Console.WriteLine("The modulus result is: " + totalMod);
            Console.ReadLine();
        }
    }
}