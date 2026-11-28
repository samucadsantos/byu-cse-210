using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        Address address1 = new Address("482 Maple Grove Lane", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Hannah Whitfield", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-1042", 24.99m, 2));
        order1.AddProduct(new Product("USB-C Cable", "UC-2210", 9.50m, 3));
        order1.AddProduct(new Product("Laptop Stand", "LS-3305", 39.00m, 1));
        orders.Add(order1);

        Address address2 = new Address("Rua das Acacias, 157", "Curitiba", "PR", "Brazil");
        Customer customer2 = new Customer("Tiago Almeida", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Mechanical Keyboard", "MK-5578", 89.90m, 1));
        order2.AddProduct(new Product("Notebook Pack", "NB-0913", 3.00m, 5));
        orders.Add(order2);

        CultureInfo usCulture = CultureInfo.GetCultureInfo("en-US");
        int orderNumber = 1;

        foreach (Order order in orders)
        {
            Console.WriteLine($"Order {orderNumber}");
            Console.WriteLine("Packing Label:");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine("Shipping Label:");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Price: {order.GetTotalCost().ToString("C", usCulture)}");
            Console.WriteLine();

            orderNumber++;
        }
    }
}
