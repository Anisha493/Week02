using System;
using System.Collections.Generic;

namespace WorkshopWeek2
{
    class Circle
    {
        public const double PI = 3.14;

        public static double CalculateArea(double radius)
        {
            return PI * radius * radius;
        }

        public static double CalculatePerimeter(double radius)
        {
            return 2 * PI * radius;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // ---------------------------
            // Task 1: Variables and String Interpolation
            // ---------------------------
            string userName = "Anisha";
            int luckyNumber = 7;
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");

            Console.WriteLine("\n---------------------------");
            // ---------------------------
            // Task 2: Constants
            // ---------------------------
            Console.WriteLine("Task 2: Constants Example");
            // Uncommenting the line below will cause a compilation error:
            // Circle.PI = 3.14159; // Error: The left-hand side of an assignment must be a variable, property or indexer
            Console.WriteLine($"Constant PI value: {Circle.PI}");
            double radius = 5;
            Console.WriteLine($"Area of Circle (r={radius}): {Circle.CalculateArea(radius)}");
            Console.WriteLine($"Perimeter of Circle (r={radius}): {Circle.CalculatePerimeter(radius)}");

            Console.WriteLine("\n---------------------------");
            // ---------------------------
            // Task 3: Data Types and Type Conversion
            // ---------------------------
            byte b = 10;
            short s = 1000;
            int i = 42;
            long l = 100000L;
            float f = 3.14f;
            double d = 3.14159;
            decimal dec = 9.99m;
            char c = 'A';
            bool flag = true;

            string intToString = i.ToString();
            double stringToDouble = Convert.ToDouble("3.14");

            Console.WriteLine($"byte: {b}");
            Console.WriteLine($"short: {s}");
            Console.WriteLine($"int: {i}");
            Console.WriteLine($"long: {l}");
            Console.WriteLine($"float: {f}");
            Console.WriteLine($"double: {d}");
            Console.WriteLine($"decimal: {dec}");
            Console.WriteLine($"char: {c}");
            Console.WriteLine($"bool: {flag}");
            Console.WriteLine($"Converted int to string: {intToString}");
            Console.WriteLine($"Converted string to double: {stringToDouble}");

            Console.WriteLine("\n---------------------------");
            // ---------------------------
            // Task 4: Array and Array Methods
            // ---------------------------
            int[] favNumbers = { 5, 9, 2, 7, 3 };
            Console.WriteLine("Original array: " + string.Join(", ", favNumbers));

            Array.Sort(favNumbers);
            Console.WriteLine("Sorted array: " + string.Join(", ", favNumbers));

            Array.Reverse(favNumbers);
            Console.WriteLine("Reversed array: " + string.Join(", ", favNumbers));

            Console.WriteLine("Elements in array using for loop:");
            for (int idx = 0; idx < favNumbers.Length; idx++)
            {
                Console.WriteLine($"Index {idx}: {favNumbers[idx]}");
            }

            int searchNumber = 7;
            int position = Array.IndexOf(favNumbers, searchNumber);
            Console.WriteLine($"Position of {searchNumber}: {position}");

            Console.WriteLine("\n---------------------------");
            // ---------------------------
            // Task 5: DateTime and TimeSpan
            // ---------------------------
            DateTime birthDate = new DateTime(2002, 5, 20);
            DateTime currentDate = DateTime.Now;
            TimeSpan ageSpan = currentDate - birthDate;
            int ageYears = (int)(ageSpan.Days / 365.25);

            Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
            Console.WriteLine($"Current date: {currentDate}");
            Console.WriteLine($"Age: {ageYears} years");
            Console.WriteLine($"Birthdate + 10 days: {birthDate.AddDays(10).ToShortDateString()}");

            Console.WriteLine("\n---------------------------");
            // ---------------------------
            // Task 6: Generic Collections (List and Dictionary)
            // ---------------------------
            List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };
            fruits.Add("Orange");
            fruits.Remove("Banana");

            Console.WriteLine("Fruits in list:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            Dictionary<int, string> fruitDict = new Dictionary<int, string>
            {
                { 1, "Apple" },
                { 2, "Mango" },
                { 3, "Orange" }
            };
            fruitDict.Add(4, "Pineapple");

            Console.WriteLine("Fruit Dictionary:");
            foreach (var kvp in fruitDict)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }
    }
}
