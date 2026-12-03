using System;

class Program
{
    static void Main(string[] args)
    {
        
        Customer customer1 = new Customer("John Doe", new Address("123 Main St", "Anytown", "CA", "USA"));

        Product product1 = new Product("Widget", "W123", 10.99, 2);
        Product product2 = new Product("Gadget", "G456", 15.49, 1);

        Order order1 = new Order(customer1);

        order1.AddProduct(product1);
        order1.AddProduct(product2);

        order1.DisplayOrderDetails();


        Customer customer2 = new Customer("Jane Smith", new Address("456 Elm St", "Othertown", "ON", "Canada"));

        Product product3 = new Product("Thingamajig", "T789", 20.00, 3);
        Product product4 = new Product("Doohickey", "D012", 5.75, 5);

        Order order2 = new Order(customer2);

        order2.AddProduct(product3);
        order2.AddProduct(product4);

        order2.DisplayOrderDetails();
    }
}