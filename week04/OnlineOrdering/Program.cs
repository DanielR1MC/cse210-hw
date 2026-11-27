using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address addr1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer cust1 = new Customer("David Martinez", addr1);

        Order order1 = new Order(cust1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-101", 24.99, 1));
        order1.AddProduct(new Product("Mechanical Keyboard", "MK-204", 69.50, 1));
        order1.AddProduct(new Product("Desk Mat", "DM-050", 15.00, 2));

        Address addr2 = new Address("48 Queen Street West", "Toronto", "ON", "Canada");
        Customer cust2 = new Customer("Lucy Kushinada", addr2);

        Order order2 = new Order(cust2);
        order2.AddProduct(new Product("USB-C Hub", "UH-310", 39.00, 1));
        order2.AddProduct(new Product("Webcam Stand", "WS-112", 18.75, 2));

        List<Order> orders = new List<Order>();
        orders.Add(order1);
        orders.Add(order2);

        foreach (Order ord in orders)
        {
            Console.WriteLine(ord.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(ord.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Price: ${ord.GetTotalCost():0.00}");
            Console.WriteLine();
            Console.WriteLine("--------------------");
            Console.WriteLine();
        }
    }
}