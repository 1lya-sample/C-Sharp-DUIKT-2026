interface IPayment
{
    string Name { get; }
    void Pay(double amount);
}

class CardPayment : IPayment
{
    public string Name => "картка";

    public void Pay(double amount)
    {
        Console.WriteLine($"  З картки списано {amount:F2} грн");
    }
}

class CashPayment : IPayment
{
    public string Name => "готівка";

    public void Pay(double amount)
    {
        Console.WriteLine($"  Отримано готівкою {amount:F2} грн");
    }
}
