using System;

namespace AreaOfShapes
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Choose a shape to calculate: ");
            Console.WriteLine("1. Rectangle");
            Console.WriteLine("2. Circle");
            Console.WriteLine("3. Triangle");

            int result = int.Parse(Console.ReadLine());
            userChoice(result);

        }
        //Area of a rectangle length * width
        static int CalculateArea(int length, int width )
        {
            Console.WriteLine("Area of the rectangle: " + length * width);
            return length * width;
        }

        //Area oif a circle: pi (3.14) * raidus^2 
        static double CalculateArea(double radius)
        {
            Console.WriteLine("Area of the circle: " + 3.14 * radius * radius);
            return 3.14 * radius * radius;
        }

        //Area of a Triangle: 0.5 * base * height
        static double CalculateArea(double baseLength, double height)
        {
            Console.WriteLine("Area of the Triangle: " + 0.5 * baseLength * height);
            return 0.5 * baseLength * height;
        }

        static void userChoice(int result)
        {

            if(result == 1)
            {
                Console.WriteLine("Enter the length of the rectangle");
                int length = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the width of the rectangle");
                int width = int.Parse(Console.ReadLine());
                CalculateArea(length, width);
                AnotherShape();
            }else if(result == 2)
            {
                Console.WriteLine("Enter the radius of the circle");
                double radius = double.Parse(Console.ReadLine());
                CalculateArea(radius);
                AnotherShape();

            } else if(result == 3)
            {
                Console.WriteLine("Enter the Base of the triangle.");
                double baseLength = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter the height of the triangle.");
                double height = double.Parse(Console.ReadLine());
                CalculateArea(baseLength, height);
                AnotherShape();

            }
            else
            {
                Console.WriteLine("Invalid Entry try again.");
                Main();
            }

        }

        static void AnotherShape()
        {
            Console.WriteLine("Would you like to calculate the area of another shape?");
            string userAnswer = Console.ReadLine();
            if(userAnswer == "no")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Main();
            }
        }

    }

}
