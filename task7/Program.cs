using task7;

void PrintOrderStatusMessage(OrderStatus status)
{
    switch (status)
    {
        case OrderStatus.Pending:
            Console.WriteLine("Order is pending.");
            break;
        case OrderStatus.Processing:
            Console.WriteLine("Order in progress.");
            break;
        case OrderStatus.Shipped:
            Console.WriteLine("Order is shaped.");
            break;
        case OrderStatus.Delivered:
            Console.WriteLine("Order is delyvered.");
            break;
        default:
            Console.WriteLine("You entered wrong!.");
        break;
    }
}

PrintOrderStatusMessage(OrderStatus.Pending);    
PrintOrderStatusMessage(OrderStatus.Shipped); 