using System.ComponentModel.DataAnnotations;

namespace projetshop;
class Program
{
    static void Main(string[] args)
    {
        Supplier s1 = new Supplier("TechSupply", "Paris", 0102030405);

        Product p1 = new Product();
        p1.setProduct("Laptop", 1200, s1);
        Product p2 = new Product();
        p2.setProduct("Mouse", 25, s1);

        Customer c1 = new Customer("Alice", "Martin", "alice@email.com");
        Console.WriteLine($"Client :\nNom : {c1.lastName}, Email : {c1.email}");

        List<Product> produits = new List<Product>();
        produits.Add(p1);
        produits.Add(p2);

        Order o1 = new Order(1, 90, true, c1, produits);
    }
}
