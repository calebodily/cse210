using System;
using System.Drawing;
using System.Reflection.Metadata;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Shapes Project.");

        List<Shape> shapes = new List<Shape>();

        Square shape1 = new Square("Blue", 4);
        Rectangle shape2 = new Rectangle("Red", 5, 3);
        Circle shape3 = new Circle("Purple", 7);

        shapes.Add(shape1);
        shapes.Add(shape2);
        shapes.Add(shape3);

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();

            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Area: {area}");
        }

    }
}