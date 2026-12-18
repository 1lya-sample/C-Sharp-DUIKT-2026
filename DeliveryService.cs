class DeliveryService
{
    private readonly List<Transport> transports = new List<Transport>();
    private readonly List<Order> activeOrders = new List<Order>();
    private readonly List<DeliveryRecord> history = new List<DeliveryRecord>();

    public void AddTransport(Transport transport)
    {
        transports.Add(transport);
        Console.WriteLine($"Додано транспорт: {transport.Name}");
    }

    public void AddOrder(Order order)
    {
        activeOrders.Add(order);
        Console.WriteLine($"Створено замовлення {order}");
    }

    public void ShowCosts(Order order)
    {
        Console.WriteLine($"Вартість доставки замовлення {order}:");

        List<Transport> suitable = transports.Where(t => t.CanTake(order)).ToList();

        if (suitable.Count == 0)
        {
            Console.WriteLine("  Жоден транспорт не може взяти це замовлення");
            return;
        }

        foreach (Transport transport in suitable)
        {
            Console.WriteLine($"  {transport.Name}: {transport.CalculateCost(order):F2} грн");
        }
    }

    public void Assign(Order order, Transport transport)
    {
        Console.Write($"Призначення замовлення №{order.Number} на {transport.Name}: ");

        if (!activeOrders.Contains(order))
        {
            Console.WriteLine("помилка, замовлення вже доставлене");
        }
        else if (FindTransport(order) != null)
        {
            Console.WriteLine("помилка, замовлення вже призначене на інший транспорт");
        }
        else if (transport.IsBusy)
        {
            Console.WriteLine("помилка, транспорт зайнятий");
        }
        else if (!transport.CanTake(order))
        {
            Console.WriteLine("помилка, транспорт не може взяти це замовлення");
        }
        else
        {
            transport.Assign(order);
            Console.WriteLine("успішно");
        }
    }

    public void Deliver(Order order, IPayment payment)
    {
        Console.WriteLine($"Доставка замовлення №{order.Number}:");

        Transport? transport = FindTransport(order);

        if (transport == null)
        {
            Console.WriteLine("  Помилка, замовлення не призначене на транспорт");
            return;
        }

        double cost = transport.CalculateCost(order);
        payment.Pay(cost);

        transport.Release();
        activeOrders.Remove(order);
        history.Add(new DeliveryRecord(order, transport.Name, cost, payment.Name));

        Console.WriteLine($"  Доставлено, {transport.Name} знову вільний");
    }

    public void ShowTransports()
    {
        Console.WriteLine("Транспорт:");

        foreach (Transport transport in transports)
        {
            Console.WriteLine($"  {transport}");
        }
    }

    public void ShowActiveOrders()
    {
        Console.WriteLine("Активні замовлення:");

        if (activeOrders.Count == 0)
        {
            Console.WriteLine("  немає");
            return;
        }

        foreach (Order order in activeOrders)
        {
            Transport? transport = FindTransport(order);
            string status = transport == null ? "не призначене" : $"везе {transport.Name}";
            Console.WriteLine($"  {order} - {status}");
        }
    }

    public void ShowHistory()
    {
        Console.WriteLine("Історія доставок:");

        if (history.Count == 0)
        {
            Console.WriteLine("  порожня");
            return;
        }

        foreach (DeliveryRecord record in history)
        {
            Console.WriteLine($"  {record}");
        }
    }

    private Transport? FindTransport(Order order)
    {
        return transports.FirstOrDefault(t => t.CurrentOrder == order);
    }
}
