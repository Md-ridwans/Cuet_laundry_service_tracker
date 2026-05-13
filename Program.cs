using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        OrderManager manager = new OrderManager();
        bool isRunning = true;

        Console.WriteLine("=== Welcome to CUET Laundry Tracker ===");
        Console.WriteLine(@"
                ========================================================
                                    PRICE LIST
                ========================================================

                Cloth Type     Wash Service     Ironing     Dry Clean
                --------------------------------------------------------
                1. Shirt            12              5            50
                2. Pant             15              6            60
                3. Sari             20              8            70
                4. Blanket          25             10            80
                5. Jacket           30             12           100
                6. Sweater          22              9            75
                7. Bedsheet         18              7            65

                ========================================================
                ");

        while (isRunning)
        {
            Console.WriteLine("\nMain Menu:");
            Console.WriteLine("1. Create New Order");
            Console.WriteLine("2. View All Orders");
            Console.WriteLine("3. Find Order by ID");
            Console.WriteLine("4. Update Order Status");
            Console.WriteLine("5. Set Delivery Date");
            Console.WriteLine("6. Exit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() !;

            switch (choice)
            {
                case "1": HandleCreateOrder(manager); break;
                case "2": manager.DisplayAllOrders(); break;
                case "3": HandleFindByOrderId(manager); break;
                case "4": HandleUpdateStatus(manager); break;
                case "5": HandleSetDeliveryDate(manager); break;
                case "6":
                    isRunning = false;
                    Console.WriteLine("Thank you! Have a great day!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

//     static void HandleCreateOrder(OrderManager manager)
// {
//     try
//     {
//         Customer customer = null;
//         LaundryOrder order = null;

        
//         while (customer == null)
//         {
//             try
//             {
//                 Console.Write("Enter Customer Name: ");
//                 string name = Console.ReadLine()?.Trim() ?? "";

//                 Console.Write("Enter Phone Number: ");
//                 string phone = Console.ReadLine()?.Trim() ?? "";

                
//                 customer = new Customer(1, name, phone);

                
//                 order = manager.CreateNewOrder(customer);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error: {ex.Message}");
//                 Console.WriteLine("Please try again.\n");
                
//             }
//         }

//         Console.WriteLine("\n--- Add Services (Multiple allowed) ---");

//         while (true)
//         {
//             Console.WriteLine("\n1. Wash      2. Dry Clean      3. Ironing      4. Finish");
//             Console.Write("Choice: ");
//             string ch = Console.ReadLine()?.Trim() ?? "";

//             if (ch == "4") break;

//             IlaundryService service = ch switch
//             {
//                 "1" => new WashService(),
//                 "2" => new DryCleanService(),
//                 "3" => new IroningService(),
//                 _ => null
//             };

//             if (service == null)
//             {
//                 Console.WriteLine("Invalid service!");
//                 continue;
//             }

//             var cloths = new Dictionary<string, int>();
//             Console.WriteLine($"\n=== Adding {service.ServiceName} Service ===");

//             while (true)
//             {
//                 Console.WriteLine("\nSelect Cloth Type:");
//                 Console.WriteLine("1. Shirt     2. Pant     3. Sari");
//                 Console.WriteLine("4. Blanket   5. Jacket   6. Sweater");
//                 Console.WriteLine("7. Bedsheet  0. Done");
//                 Console.Write("Enter choice: ");

//                 string clothChoice = Console.ReadLine()?.Trim() ?? "";
//                 if (clothChoice == "0") break;

//                 string type = clothChoice switch
//                 {
//                     "1" => "shirt",
//                     "2" => "pant",
//                     "3" => "sari",
//                     "4" => "blanket",
//                     "5" => "jacket",
//                     "6" => "sweater",
//                     "7" => "bedsheet",
//                     _ => null
//                 };

//                 if (type == null)
//                 {
//                     Console.WriteLine("Invalid choice! Please select 1-7.");
//                     continue;
//                 }

               
//                 while (true)
//                 {
//                     Console.Write($"Quantity for {GetClothDisplayName(type)}: ");
//                     string qtyInput = Console.ReadLine()?.Trim() ?? "";

//                     if (int.TryParse(qtyInput, out int qty) && qty > 0)
//                     {
//                         cloths[type] = cloths.GetValueOrDefault(type, 0) + qty;
//                         Console.WriteLine($"Added: {qty} x {GetClothDisplayName(type)}");
//                         break;
//                     }
//                     else
//                     {
//                         Console.WriteLine("Invalid quantity! Please enter a positive number.");
//                     }
//                 }
//             }

//             if (cloths.Count > 0)
//             {
//                 order.AddService(service, cloths);
//                 Console.WriteLine($"{service.ServiceName} service added!");
//             }
//             else
//             {
//                 Console.WriteLine("No cloths added for this service.");
//             }
//         }

//         if (order.Services.Count == 0)
//         {
//             Console.WriteLine("No services added. Order not created.");
//             return;
//         }

//         Console.WriteLine("\nOrder Created Successfully!");
//         Console.WriteLine($"Customer : {order.Customer.Name}");
//         Console.WriteLine($"Total    : ${order.TotalPrice}");
//         Console.WriteLine("----------------------------------------");
//     }
//     catch (Exception ex)
//     {
//         Console.WriteLine($"Error: {ex.Message}");
//     }
// }

    static void HandleCreateOrder(OrderManager manager)
    {
        try
        {
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine()?.Trim() ?? "";

            // Customer validation will throw exceptions from Customer class
            Customer customer = new Customer(1, name, phone);

            LaundryOrder order = manager.CreateNewOrder(customer);

            Console.WriteLine("\n--- Add Services (You can add multiple) ---");

            while (true)
            {
                Console.WriteLine("\n1. Wash   2. Dry Clean   3. Ironing   4. Finish Adding Services");
                Console.Write("Choice: ");
                string ch = Console.ReadLine()?.Trim() ?? "";

                if (ch == "4") break;

                IlaundryService service = ch switch
                {
                    "1" => new WashService(),
                    "2" => new DryCleanService(),
                    "3" => new IroningService(),
                    _ => null
                };

                if (service == null)
                {
                    Console.WriteLine("Invalid service choice!");
                    continue;
                }

                var cloths = new Dictionary<string, int>();

                Console.WriteLine($"\n=== Adding {service.ServiceName} Service ===");

                while (true)
                {
                    Console.WriteLine("\nSelect Cloth Type:");
                    Console.WriteLine("1. Shirt     2. Pant     3. Sari");
                    Console.WriteLine("4. Blanket   5. Jacket   6. Sweater");
                    Console.WriteLine("7. Bedsheet  0. Done for this service");
                    Console.Write("Enter choice: ");

                    string clothChoice = Console.ReadLine()?.Trim() ?? "";

                    if (clothChoice == "0") break;

                    string type = clothChoice switch
                    {
                        "1" => "shirt",
                        "2" => "pant",
                        "3" => "sari",
                        "4" => "blanket",
                        "5" => "jacket",
                        "6" => "sweater",
                        "7" => "bedsheet",
                        _ => null
                    };

                    if (type == null)
                    {
                        Console.WriteLine("Invalid cloth type!");
                        continue;
                    }

                    Console.Write($"Quantity for {GetClothDisplayName(type)}: ");
                    if (int.TryParse(Console.ReadLine(), out int qty) && qty > 0)
                    {
                        cloths[type] = cloths.GetValueOrDefault(type, 0) + qty;
                        Console.WriteLine($"Added: {qty} x {GetClothDisplayName(type)}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid quantity! Must be positive number.");
                    }
                }

                if (cloths.Count > 0)
                {
                    order.AddService(service, cloths);
                    Console.WriteLine($"{service.ServiceName} service added successfully!\n");
                }
                else
                {
                    Console.WriteLine("No cloths added for this service.");
                }
            }

            // Final validation
            if (order.Services.Count == 0)
            {
                Console.WriteLine("No services added. Order creation cancelled.");
                return;
            }

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("ORDER CREATED SUCCESSFULLY!");
            Console.WriteLine(order.ToShortString());
            Console.WriteLine(new string('=', 50));
        }
        catch (Exception ex) when (ex.Message.Contains("Name") || ex.Message.Contains("Phone"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Customer Error: {ex.Message}");
            Console.ResetColor();
        }
        catch (ArgumentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Validation Error: {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Unexpected Error: {ex.Message}");
            Console.ResetColor();
        }
    }

    static string GetClothDisplayName(string type)
    {
        return type switch
        {
            "shirt" => "Shirt",
            "pant" => "Pant",
            "sari" => "Sari",
            "blanket" => "Blanket",
            "jacket" => "Jacket",
            "sweater" => "Sweater",
            "bedsheet" => "Bedsheet",
            _ => type
        };
    }

    static void HandleFindByOrderId(OrderManager manager)
    {
        Console.Write("Enter Order ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            manager.FindOrderById(id);
        }
        else
        {
            Console.WriteLine("Invalid Order ID!");
        }
    }

    static void HandleUpdateStatus(OrderManager manager)
    {
        Console.Write("Enter Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        Console.WriteLine("1. Pending\n2. Inprogress\n3. ReadyforPickup\n4. Delivered\n5. Cancelled");
        string s = Console.ReadLine() ?? "";

        OrderStatus status = s switch
        {
            "1" => OrderStatus.Pending,
            "2" => OrderStatus.Inprogress,
            "3" => OrderStatus.ReadyforPickup,
            "4" => OrderStatus.Delivered,
            "5" => OrderStatus.Cancelled,
            _ => OrderStatus.Pending
        };

        manager.UpdateOrderStatus(id, status);
    }

    static void HandleSetDeliveryDate(OrderManager manager)
    {
        Console.Write("Enter Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Order ID");
            return;
        }

        Console.Write("Enter New Delivery Date (yyyy-mm-dd): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime newDate))
        {
            manager.SetDeliveryDate(id, newDate);
        }
        else
        {
            Console.WriteLine("Invalid date format!");
        }
    }
}