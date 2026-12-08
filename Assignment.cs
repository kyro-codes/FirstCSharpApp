// using System;

// class SimpleCalculator
// {
//     static void Main()
//     {
//         Console.Write("Enter first number: ");
//         double num1 = Convert.ToDouble(Console.ReadLine());

//         Console.Write("Enter second number: ");
//         double num2 = Convert.ToDouble(Console.ReadLine());

//         Console.WriteLine($"Sum: {num1 + num2}");
//         Console.WriteLine($"Difference: {num1 - num2}");
//         Console.WriteLine($"Product: {num1 * num2}");
//         if (num2 != 0)
//             Console.WriteLine($"Quotient: {num1 / num2}");
//         else
//             Console.WriteLine("Cannot divide by zero.");
//     }
// }

// using System;

// class MultiplicationTable
// {
//     static void Main()
//     {
//         Console.Write("Enter a number: ");
//         int num = Convert.ToInt32(Console.ReadLine());

//         for (int i = 1; i <= 12; i++)
//         {
//             Console.WriteLine($"{num} x {i} = {num * i}");
//         }
//     }
// }

// using System;

// class GradeEvaluator
// {
//     static void Main()
//     {
//         Console.Write("Enter student score (0-100): ");
//         int score = Convert.ToInt32(Console.ReadLine());

//         if (score >= 70 && score <= 100)
//             Console.WriteLine("Grade: A");
//         else if (score >= 60)
//             Console.WriteLine("Grade: B");
//         else if (score >= 50)
//             Console.WriteLine("Grade: C");
//         else if (score >= 40)
//             Console.WriteLine("Grade: D");
//         else
//             Console.WriteLine("Grade: F");
//     }
// }

// using System;

// class ArrayPractice
// {
//     static void Main()
//     {
//         int[] numbers = new int[5];

//         Console.WriteLine("Enter 5 integers:");
//         for (int i = 0; i < numbers.Length; i++)
//         {
//             numbers[i] = Convert.ToInt32(Console.ReadLine());
//         }

//         int largest = numbers[0];
//         int smallest = numbers[0];

//         foreach (int num in numbers)
//         {
//             if (num > largest) largest = num;
//             if (num < smallest) smallest = num;
//         }

//         Console.WriteLine($"Largest number: {largest}");
//         Console.WriteLine($"Smallest number: {smallest}");
//     }
// }

// using System;

// class FactorialCalculator
// {
//     static void Main()
//     {
//         Console.Write("Enter a number: ");
//         int num = Convert.ToInt32(Console.ReadLine());

//         Console.WriteLine($"Factorial of {num} is {Factorial(num)}");
//     }

//     static int Factorial(int n)
//     {
//         if (n == 0 || n == 1)
//             return 1;
//         return n * Factorial(n - 1);
//     }
// }

// Console.WriteLine($"{n} X {i}")

// using System;

// class Program
// {
//     static void Main()
//     {
//         Console.Write("Enter your name: ");
//         string name = "Victor";

//         Console.WriteLine("Hello " + name);
//     }
// }

// using System;

// class Program
// {
//     static void Main()
//     {
//         Console.Write("Enter your name: ");
//         string name = Console.ReadLine() ?? "Guest";

//         Console.Write("Enter your age: ");
//         double age = Convert.ToDouble(Console.ReadLine());

//         Console.WriteLine($"Hello {name}, you are {age} years old.");
//     }
// }
