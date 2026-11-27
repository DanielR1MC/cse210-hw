using System;
using System.Collections.Generic;

public class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public double GetTotalCost()
    {
        double productsTotal = 0;

        foreach (Product item in _products)
        {
            productsTotal += item.GetTotalCost();
        }

        double shippingCost = _customer.LivesInUsa() ? 5 : 35;
        return productsTotal + shippingCost;
    }

    public string GetPackingLabel()
    {
        string label = "Packing Label:\n";

        foreach (Product item in _products)
        {
            label += $"{item.GetPackingInfo()}\n";
        }

        return label.TrimEnd();
    }

    public string GetShippingLabel()
    {
        return $"Shipping Label:\n{_customer.GetName()}\n{_customer.GetAddress().GetFullAddress()}";
    }
}