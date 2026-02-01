Console.Write("Enter the number: ");
try
{
    int number = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"{number} * {number} = {number*number}");
}
catch (FormatException)
{
    Console.WriteLine("Invalid input, please enter a number!");
}


