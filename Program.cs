using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаб_2_нерук
{
    class Rectangle
    {
        private double side1;
        private double side2;

        public Rectangle(double side1, double side2)
        {
            this.side1 = side1;
            this.side2 = side2;
        }

        public double CalculateArea()
        {
            return side1 * side2;
        }

        public double CalculatePerimeter()
        {
            return 2 * (side1 + side2);
        }

        public double Area
        {
            get { return CalculateArea(); }
        }

        public double Perimeter
        {
            get { return CalculatePerimeter(); }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введіть довжину першої сторони: ");
            double s1 = double.Parse(Console.ReadLine());

            Console.Write("Введіть довжину другої сторони: ");
            double s2 = double.Parse(Console.ReadLine());

            Rectangle rect = new Rectangle(s1, s2);

            Console.WriteLine($"Периметр: {rect.Perimeter}");
            Console.WriteLine($"Площа: {rect.Area}");

            Console.ReadKey();
        }
    }
}