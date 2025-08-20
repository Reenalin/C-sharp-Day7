using System;

// ------------------- Base Class -------------------
abstract class Shape   // abstract class (cannot be instantiated directly)
{
    public string Color { get; set; }

    // Virtual method (can be overridden, but has default behavior)
    public virtual void Draw()
    {
        Console.WriteLine("Drawing a generic shape.");
    }

    // Abstract method (must be implemented by derived classes)
    public abstract double GetArea();
}

// ------------------- Derived Class -------------------
class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius, string color)
    {
        Radius = radius;
        Color = color;
    }

    // Overriding abstract method
    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }

    // Overriding virtual method
    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} circle with radius {Radius}");
    }
}

// ------------------- Another Derived Class -------------------
class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height, string color)
    {
        Width = width;
        Height = height;
        Color = color;
    }

    // Must override abstract method
    public override double GetArea()
    {
        return Width * Height;
    }

    // Can override virtual method (optional)
    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} rectangle of {Width}x{Height}");
    }
}

// ------------------- Interface -------------------
interface IResizable
{
    void Resize(double factor);   // interface methods have no body
}

// ------------------- Implementing Interface -------------------
class ResizableCircle : Circle, IResizable
{
    public ResizableCircle(double radius, string color) : base(radius, color) { }

    public void Resize(double factor)
    {
        Radius *= factor;
        Console.WriteLine($"Resized circle, new radius: {Radius}");
    }
}

// ------------------- Program Entry -------------------
class Program
{
    static void Main()
    {
        Shape circle = new Circle(5, "Red");        // Base class reference -> derived object
        Shape rect = new Rectangle(4, 6, "Blue");

        circle.Draw();  // Calls Circle.Draw() (overridden)
        rect.Draw();    // Calls Rectangle.Draw() (overridden)

        Console.WriteLine($"Circle area: {circle.GetArea()}");
        Console.WriteLine($"Rectangle area: {rect.GetArea()}");

        // Interface usage
        IResizable resizable = new ResizableCircle(3, "Green");
        resizable.Resize(2);
    }
}

