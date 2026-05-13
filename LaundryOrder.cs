public class ServiceItem
{
    public IlaundryService Service { get; }
    public Dictionary<string, int> Cloths { get; }
    public decimal TotalPrice { get; }

    public ServiceItem(IlaundryService service, Dictionary<string, int> cloths)
    {
        Service = service;
        Cloths = new Dictionary<string, int>(cloths);
        TotalPrice = service.CalculatePrice(cloths);
    }
}

public class LaundryOrder
{
    public int OrderId { get; private set; }
    public Customer Customer { get; private set; }
    public List<ServiceItem> Services { get; private set; } = new List<ServiceItem>();
    public OrderStatus Status { get; private set; }
    public DateTime OrderDate { get; private set; }
    public DateTime DeliveryDate { get; private set; }

    public decimal TotalPrice => Services.Sum(s => s.TotalPrice);

    public LaundryOrder(int orderId, Customer customer)
    {
        if (orderId <= 0) throw new ArgumentException("Order id must be positive");
        if (customer == null) throw new ArgumentException("Customer is required");

        OrderId = orderId;
        Customer = customer;
        Status = OrderStatus.Pending;
        OrderDate = DateTime.Now;
        DeliveryDate = OrderDate.AddDays(2);
    }

    public void AddService(IlaundryService service, Dictionary<string, int> cloths)
    {
        if (service == null || cloths == null || cloths.Count == 0)
            throw new ArgumentException("Service and items required");

        Services.Add(new ServiceItem(service, cloths));
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        Status = newStatus;
    }

    public void SetDeliveryDate(DateTime newDeliveryDate)
    {
        DeliveryDate = newDeliveryDate;
    }

    public string ToShortString()
    {
        return string.Format("{0,-8} | {1,-20} | {2,-15} | ${3,-10} | {4,-12}",
        OrderId,
        Customer.Name.Length > 20 ? Customer.Name.Substring(0, 17) + "..." : Customer.Name,
        Customer.PhoneNumber,
        TotalPrice,
        DeliveryDate.ToString("yyyy-MM-dd"));
    }

    public override string ToString()
    {
        string serviceDetails = string.Join("\n              ", 
            Services.Select(s => $"{s.Service.ServiceName} - {string.Join(", ", s.Cloths.Select(c => $"{c.Key} x{c.Value}"))}"));

        return $"Order ID     : {OrderId}\n" +
               $"Customer    : {Customer.Name}\n" +
               $"Phone       : {Customer.PhoneNumber}\n" +
               $"Service     : {serviceDetails}\n" +
               $"Total Price : ${TotalPrice}\n" +
               $"Status      : {Status}\n" +
               $"Order Date  : {OrderDate:yyyy-MM-dd HH:mm}\n" +
               $"Delivery Date: {DeliveryDate:yyyy-MM-dd}\n" +
               $"----------------------------------------";
    }
}
