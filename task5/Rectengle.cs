namespace task5;

public class Rectengle:Shape
{
    public double Width{get;set;}
    public double Heigt{get;set;}

    public Rectengle(double width, double height)
    {
        Width = width;
        Heigt = height;
    }

    public override void Area()
    {
        Console.WriteLine($"The area rectengle is {Heigt*Width}");
    }

}
