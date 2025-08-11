using System.Buffers.Text;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO.Pipelines;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_Session06_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1-Explain the difference between passing (Value type parameters) by value and by reference then write a suitable c# example.

            / Pass by value : لما تبعت  int أو أي value type، بيتنسخ القيمة جوه function. تعديل المتغير داخل function مش هيأثر على المتغير الأصلي قدام اللي نادى الدالة.

            / Pass by reference(باستخدام ref): بدل ما ابعت نسخة، بتبعت reference لمكان المتغير نفسه.يعني تعديل على المتغير داخل function هيأثر على المتغير الأصلي.

            int a = 10;
            Console.WriteLine(" Before : a = " + a);

            IncrementByValue(a);
            Console.WriteLine("After IncrementByValue: a = " + a);

            IncrementByRef(ref a);
            Console.WriteLine("After IncrementByRef: a = " + a);

            #endregion

            #region Q2-Explain the difference between passing (Reference type parameters) by value and by reference then write a suitable c# example.

            Pass by value: When you pass a value type(ex : int) by value, a copy of the value is passed.
            Changes inside the method do not affect the original variable.

             Pass by reference(using ref): Instead of passing a copy, you pass a reference to the actual variable.
             Changes inside the method affect the original variable.

            Person p = new Person("Abdelrahman");
            Console.WriteLine("Before: p.Name = " + p.Name);

            ChangeName(p);
            Console.WriteLine("After ChangeName: p.Name = " + p.Name);

            ReplacePerson(p);
            Console.WriteLine("After ReplacePerson: p.Name = " + p.Name);

            ReplacePersonRef(ref p);
            Console.WriteLine("After ReplacePersonRef: p.Name = " + p.Name);


            #endregion

            #region Q3-Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers

            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            int sumResult, subResult;

            Calculate(num1, num2, out sumResult, out subResult);

            Console.WriteLine("Summation = " + sumResult);
            Console.WriteLine("Subtraction = " + subResult);
            #endregion

            #region Q4-Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            int result = SumDigits(number);

            Console.WriteLine($"The sum of the digits of the number {number} is: {result}");

            #endregion

            #region Q5-Create a function named "IsPrime", which receives an integer number and retuns true if it is prime, or false if it is not:

            Console.Write("Enter a Number : ");
            int number = int.Parse(Console.ReadLine());

            if (IsPrime(number))
            {
                Console.WriteLine($"{number} is a prime number");
            }

            else
            {
                Console.WriteLine($"{number} is not a prime number");
            }

            #endregion

            #region Q6-Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters

            int[] numbers = { 1, 2, 3, 4, 5 };

            int min = 0, max = 0;

            MinMaxArray(numbers, ref min, ref max);

            Console.WriteLine("Minimum value: " + min);
            Console.WriteLine("Maximum value: " + max);

            #endregion

            #region Q7-Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter
            Console.Write("Enter a number ");
            int num = int.Parse(Console.ReadLine());

            long Result = Factorial(num);
            Console.WriteLine($"Factorial of {num} is: {Result}");

            #endregion

            #region Q8-Create a function named "ChangeChar" to modify a letter in a certain position(0 based) of a string, replacing it with a different letter

            Console.Write("Enter a word : ");
            string original = Console.ReadLine();

            Console.Write("Enter position (0-based): ");
            int position = int.Parse(Console.ReadLine());

            Console.Write("Enter new character: ");
            char newChar = Console.ReadLine()[0];

            string result = ChangeChar(original, position, newChar);

            Console.WriteLine("Result: " + result);

            #endregion
        }

        //Q1
        static void IncrementByValue(int x)
        {
            x = x + 2;
            Console.WriteLine("Inside IncrementByValue: x = " + x);
        }

        static void IncrementByRef(ref int x)
        {
            x = x + 2;
            Console.WriteLine("Inside IncrementByRef: x = " + x);
        }


        //Q2

        static void ChangeName(Person person)
        {
            person.Name = "Abdo";
            Console.WriteLine("Inside ChangeName: person.Name = " + person.Name);

        }

        static void ReplacePerson(Person person)
        {
            person = new Person("Gaber");
            Console.WriteLine("Inside ReplacePerson: person.Name = " + person.Name);

        }

        static void ReplacePersonRef(ref Person person)
        {
            person = new Person("Mohamed");
            Console.WriteLine("Inside ReplacePerson: person.Name = " + person.Name);

        }

        //Q3
        static void Calculate(int a, int b, out int sum, out int sub)
        {
            sum = a + b;
            sub = a - b;
        }

        //Q4
        static int SumDigits(int num)
        {
            int sum = 0;

            while (num > 0)
            {
                int digit = num % 10;
                sum += digit;
                num /= 10;
            }

            return sum;
        }

        //Q5
        static bool IsPrime(int num)
        {
            if (num <= 0)
                return false;
            for (int i = 2; i < Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                    return false;
            }
            return true;
        }

        //Q6
        static void MinMaxArray(int[] arr, ref int min, ref int max)
        {
            min = arr[0];
            max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                    min = arr[i];

                if (arr[i] > max)
                    max = arr[i];
            }
        }

        //Q7
        static long Factorial(int n)
        {
            long fact = 1;
            for (int i = 1; i < n; i++)
            {
                fact *= i;
            }

            return fact;
        }

        //Q8
        static string ChangeChar(string text, int position, char newchar)
        {
            if (position < 0 || position >= text.Length)
            {
                return "Invalid position!";
            }

            char[] chars = text.ToCharArray();
            chars[position] = newchar;
            return new string(chars);
        }

    }

}
