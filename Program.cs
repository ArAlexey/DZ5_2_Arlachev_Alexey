using System.Drawing;
using System;

namespace DZ5_Arlachev_Alexey
{
    abstract class Shape
    {
        public abstract void GetArea();
    }
    class Rectangle: Shape
    {
        public double length {  get; set; }
        public double width { get; set; }
        public Rectangle (double len, double wid)
        {
            length = wid;
            width = len;
        }
        public override void GetArea()
        {
            double area = length * width;
            Console.WriteLine($"Площадь прямоугольника: {area}");
        }
    }
    class Circle: Shape 
    {
        public double radius { get; set; }
        public double PI { get; private set; } = 3.14;
        public Circle (double rad)
        {
            radius = rad;
        }
        public override void GetArea()
        {
            double area = Math.Pow(radius, 2) * PI;
            Console.WriteLine($"Площадь круга: {area}");
        }
    }
    public class Coordinate
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Coordinate(double p1, double p2)
        {
            X = p1;
            Y = p2;
        }

        public static Coordinate operator ++(Coordinate p)
        {
            return new Coordinate(p.X++, p.Y++);
        }
        public static Coordinate operator --(Coordinate p)
        {
            return new Coordinate(p.X--, p.Y--);
        }
        public static Coordinate operator -(Coordinate p)
        {
            p.X = -p.X;
            p.Y = -p.Y;
            return p;
        }
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        public override bool Equals(object? obj)
        {
            return this.ToString() == obj.ToString();
        }
        public static bool operator ==(Coordinate p1, Coordinate p2)
        {
            return p1.Equals(p2);
        }
        public static bool operator !=(Coordinate p1, Coordinate p2)
        {
            return !(p1 == p2);
        }
        public static bool operator >(Coordinate p1, Coordinate p2)
        {
            return Math.Sqrt(p1.X * p1.X + p1.Y * p1.Y) > Math.Sqrt(p2.X * p2.X + p2.Y * p2.Y);
        }
        public static bool operator <(Coordinate p1, Coordinate p2)
        {
            return Math.Sqrt(p1.X * p1.X + p1.Y * p1.Y) < Math.Sqrt(p2.X * p2.X + p2.Y * p2.Y);
        }
        public static bool operator true(Coordinate p1)
        {
            return p1.X != 0 || p1.Y != 0 ? true : false;
        }
        public static bool operator false(Coordinate p1)
        {
            return p1.X == 0 || p1.Y == 0 ? true : false;
        }
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    public class Complex
    {
        public double Re { get; set;}
        public double Im { get; set;}
        public Complex (double p1, double p2)
        {
            Re = p1;
            Im = p2;
        }

        public static Complex operator +(Complex num, Complex num1)
        {
            return new Complex(num.Re + num1.Re, num.Im + num1.Im);
        }
        public static Complex operator -(Complex num, Complex num1)
        {
            return new Complex(num.Re - num1.Re, num.Im - num1.Im);
        }
        public override string ToString()
        {
            return $"{Re}, {Im}";
        }
    }
    public class BankAccount
    {
        public double Balance { get; set;}
        public BankAccount (double balance)
        {
            Balance = balance;
        }
        public static bool operator true(BankAccount p1)
        {
            return p1.Balance > 0 ? true : false;
        }
        public static bool operator false(BankAccount p1)
        {
            return p1.Balance <= 0 ? true : false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание №1\n\n");
            Shape[] shapes = new Shape[] { new Rectangle(9.8, 7.2), new Circle(2.3) };
            foreach (Shape shape in shapes)
            {
                shape.GetArea();
            }
            Console.WriteLine("\n");
            Console.WriteLine("Задание №2\n\n");
            Coordinate coordinate = new Coordinate(2.6, 3.5);
            Coordinate coordinate1 = new Coordinate(1.8, 2.3);
            Console.WriteLine($"Инкремент координаты {coordinate} равен: {coordinate++}");
            Console.WriteLine($"Декремент координаты {coordinate} равен: {coordinate--}");
            Console.WriteLine($"Унарный минус координаты {coordinate} равен: {-coordinate}\n");
            Console.WriteLine("Задание №3\n\n");
            Complex k1 = new Complex(2.4, 6.8);
            Complex k2 = new Complex(1.6, 4.2);
            Console.WriteLine($"Сумма комплексных чисел: {k1} и {k2} равна  {k1 + k2}");
            Console.WriteLine($"Разница комплексных чисел: {k1} и {k2} равна  {k1 - k2}\n");
            Console.WriteLine("Задание №4\n\n");
            Console.WriteLine($"Координата 1 > Координата 2: {coordinate > coordinate1}");
            Console.WriteLine($"Координата 1 < Координата 2: {coordinate < coordinate1}");
            Console.WriteLine($"Координата 1 == Координата 2: {coordinate == coordinate1}");
            Console.WriteLine($"Координата 1 != Координата 2: {coordinate != coordinate1}\n");
            Console.WriteLine("Задание №5\n\n");
           BankAccount account1 = new BankAccount(1000);
            BankAccount account2 = new BankAccount(-500);
            BankAccount account3 = new BankAccount(0);
            if (account1) Console.WriteLine("Счет положительный"); 
            if (account2) Console.WriteLine("Счет отрицательный");
            if (account3) Console.WriteLine("Счет равен нулю");
        }
    }
}
