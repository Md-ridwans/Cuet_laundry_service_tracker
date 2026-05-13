using System;
using System.Collections.Generic;
using System.Linq;

public class OrderManager
{
    private List<LaundryOrder> orders = new List<LaundryOrder>();
    private int idCounter = 1;

    public LaundryOrder CreateNewOrder(Customer customer)
    {
        var order = new LaundryOrder(idCounter++, customer);
        orders.Add(order);
        return order;
    }

    public void DisplayAllOrders()
{
    if (!orders.Any())
    {
        Console.WriteLine("No orders found.");
        return;
    }

    Console.WriteLine("\n=== ALL ORDERS ===");
    Console.WriteLine("Order ID | Customer Name        | Phone Number    | Total Price | Delivery Date");
    Console.WriteLine("---------+----------------------+-----------------+-------------+--------------");
    
    foreach (var order in orders)
    {
        Console.WriteLine(order.ToShortString());
        Console.WriteLine("--------------------------------------------------------------------------------");
    }
    
}

    public void FindOrderById(int orderId)
    {
        var order = orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order == null)
        {
            throw new OrderNotFoundException($"Order with ID {orderId} not found!");
        }

        Console.WriteLine($"\n=== ORDER DETAILS (ID: {orderId}) ===");
        Console.WriteLine(order.ToString());
    }

    public void UpdateOrderStatus(int orderId, OrderStatus newStatus)
    {
        var order = orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order == null)
        {
            throw new OrderNotFoundException($"Order with ID {orderId} not found!");
        }
        order.UpdateStatus(newStatus);
        Console.WriteLine($"Order #{orderId} status updated to: {newStatus}");
    }

    public void SetDeliveryDate(int orderId, DateTime deliveryDate)
    {
        var order = orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order == null)
        {
            throw new OrderNotFoundException($"Order with ID {orderId} not found!");
        }

        order.SetDeliveryDate(deliveryDate);
        Console.WriteLine($"Delivery date updated for Order #{orderId}");
    }
}