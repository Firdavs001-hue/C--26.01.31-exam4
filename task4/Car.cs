namespace task4;

public class Car
{
    public string Brand{get;set;} = string.Empty;
    public string Model{get;set;} = string.Empty;
    public int Year{get;set;} 

    public void Drive()
    {
        Console.WriteLine($"{Brand} {Model} is driving.");
    }
}
