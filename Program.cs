using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        DeliveryService service = new DeliveryService();

        Title("Створення транспорту");
        Bike bike = new Bike();
        Car car = new Car();
        Truck truck = new Truck();
        service.AddTransport(bike);
        service.AddTransport(car);
        service.AddTransport(truck);

        Title("Створення замовлень");
        Order documents = new Order(1, "Документи", 1, 5);
        Order pizza = new Order(2, "Піца", 3, 25);
        Order fridge = new Order(3, "Холодильник", 80, 12);
        Order bricks = new Order(4, "Цегла", 3000, 40);
        Order container = new Order(5, "Контейнер", 20000, 100);
        service.AddOrder(documents);
        service.AddOrder(pizza);
        service.AddOrder(fridge);
        service.AddOrder(bricks);
        service.AddOrder(container);

        Title("Початковий стан");
        service.ShowTransports();
        service.ShowActiveOrders();
        service.ShowHistory();

        Title("Вартість доставки");
        service.ShowCosts(documents);
        service.ShowCosts(pizza);
        service.ShowCosts(fridge);
        service.ShowCosts(bricks);
        service.ShowCosts(container);

        Title("Призначення замовлень");
        service.Assign(pizza, bike);
        service.Assign(fridge, bike);
        service.Assign(container, truck);
        service.Assign(documents, bike);
        service.Assign(pizza, car);
        service.Assign(fridge, car);
        service.Assign(fridge, truck);
        service.Assign(bricks, truck);
        service.Assign(documents, car);

        Title("Стан після призначення");
        service.ShowTransports();
        service.ShowActiveOrders();

        Title("Доставка");
        service.Deliver(bricks, new CashPayment());
        service.Deliver(documents, new CardPayment());
        service.Deliver(pizza, new CashPayment());
        service.Deliver(fridge, new CardPayment());
        service.Deliver(documents, new CardPayment());

        Title("Повторне призначення");
        service.Assign(documents, car);
        service.Assign(bricks, truck);
        service.Deliver(bricks, new CashPayment());

        Title("Підсумок");
        service.ShowTransports();
        service.ShowActiveOrders();
        service.ShowHistory();
    }

    static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"===== {text} =====");
    }
}
