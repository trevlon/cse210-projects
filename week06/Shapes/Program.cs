using System;
using System.Drawing;
using System.Reflection.Metadata;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Shapes Project.");
        Square squareArea = new Square("Blue", 5);
        // Console.WriteLine($"Square Area: {squareArea.GetArea()} \nColor: {squareArea.GetColor()}");

        Rectangle rectangleArea = new Rectangle("Green", 4, 2);
        // Console.WriteLine($"Rectangle Area: {rectangleArea.GetArea()} \nColor: {rectangleArea.GetColor()}");

        Circle circleArea = new Circle("Grey", 10);
        // Console.WriteLine($"Circle Area: {circleArea.GetArea()} \nColor: {circleArea.GetColor()}");

        List<Shape> listOfShapes = new List<Shape>();
        listOfShapes.Add(squareArea);
        listOfShapes.Add(rectangleArea);
        listOfShapes.Add(circleArea);

        foreach(Shape sh in listOfShapes)
        {
            Console.WriteLine($"Color: {sh.GetColor()} \nArea: {sh.GetArea()}");
        }

    }
}