abstract class Transport
{
    public string Name { get; }
    public double MaxWeight { get; }
    public Order? CurrentOrder { get; private set; }
    public bool IsBusy => CurrentOrder != null;

    protected Transport(string name, double maxWeight)
    {
        Name = name;
        MaxWeight = maxWeight;
    }

    public abstract double CalculateCost(Order order);

    public virtual bool CanTake(Order order)
    {
        return order.Weight <= MaxWeight;
    }

    public void Assign(Order order)
    {
        CurrentOrder = order;
    }

    public void Release()
    {
        CurrentOrder = null;
    }

    public override string ToString()
    {
        string status = IsBusy ? $"зайнятий замовленням №{CurrentOrder!.Number}" : "вільний";
        return $"{Name} (до {MaxWeight} кг) - {status}";
    }
}

class Bike : Transport
{
    public double MaxDistance { get; } = 10;

    public Bike() : base("Велосипед", 15) { }

    public override double CalculateCost(Order order)
    {
        return 20 + 5 * order.Distance;
    }

    public override bool CanTake(Order order)
    {
        return base.CanTake(order) && order.Distance <= MaxDistance;
    }
}

class Car : Transport
{
    public Car() : base("Автомобіль", 500) { }

    public override double CalculateCost(Order order)
    {
        return 50 + 8 * order.Distance + 1 * order.Weight;
    }
}

class Truck : Transport
{
    public Truck() : base("Вантажівка", 10000) { }

    public override double CalculateCost(Order order)
    {
        return 200 + 15 * order.Distance + 0.5 * order.Weight;
    }
}
