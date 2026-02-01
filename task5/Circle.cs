namespace task5;

public class Circle:Shape
{
    private double Radius{get;set;}

    public Circle(double radius)
    {
        Radius = radius;
    }
    public override void Area()
    {
        Console.WriteLine($"The area circle is {3.14*Radius*Radius}");
    }

}
