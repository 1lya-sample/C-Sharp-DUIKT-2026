class DeliveryRecord
{
    public Order Order { get; }
    public string TransportName { get; }
    public double Cost { get; }
    public string PaymentName { get; }

    public DeliveryRecord(Order order, string transportName, double cost, string paymentName)
    {
        Order = order;
        TransportName = transportName;
        Cost = cost;
        PaymentName = paymentName;
    }

    public override string ToString()
    {
        return $"{Order} - {TransportName}, {Cost:F2} грн, оплата: {PaymentName}";
    }
}
