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
        Console.WriteLine($"Produits commandés : \nNom du produit : {o1.Products[0].name}\nPrix : {o1.Products[0].price}€\nFournisseur : {o1.Products[0].getSupplier().Name}\nID = {o1.Products[0].getID()}");
        Console.WriteLine($"Produits commandés : \nNom du produit : {o1.Products[1].name}\nPrix : {o1.Products[1].price}€\nFournisseur : {o1.Products[1].getSupplier().Name}\nID = {o1.Products[1].getID()}");
        double total = o1.Products[0].price + o1.Products[1].price;
        Console.WriteLine($"Montant total de la commande : {total}€");

        //deuxieme scénario de test

        Customer c2 = new Customer("Bob", "Durand", "bob@email.com");

        Product p3 = new Product();
        p3.setProduct("Keyboard", 80, s1);

        List<Product> orderProduct = new List<Product>();
        orderProduct.Add(p3);
        
        Order o2 = new Order(2, 90, true, c2, produits);
        o2.displayProducts();
        Console.WriteLine($"Montant total de la commande : {o2.CalculateTotal()}");
    }
}
