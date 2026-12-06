using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Square("Red", 5));
        shapes.Add(new Rectangle("Blue", 4, 6));
        shapes.Add(new Circle("Green", 3));

        foreach(Shape shape in shapes)
        {
            double shape_area = shape.GetArea();
            string shape_name = shape.GetType().Name;
            Console.WriteLine($"The {shape_name} area is {shape_area:F2}");
        }
    }
}