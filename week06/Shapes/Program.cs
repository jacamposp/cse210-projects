using System;

class Program
{
    static void Main(string[] args)
    {

        List<Shape> shapes = new List<Shape>
        {
            new Square("blue", 8),
            new Rectangle("Yellow", 5, 5),
            new Circle("Green", 2)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"{shape.GetColor()}: {shape.GetArea()}");
        }
    }
}