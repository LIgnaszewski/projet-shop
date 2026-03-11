using System.ComponentModel.DataAnnotations;

namespace projet3;

class Product
{
    public string name;
    public double price;

    public void setProduct(string name, double price)
    {
        this.name = name;
        this.price = price;
    }

    public void getProduct()
    {
        Console.WriteLine($"Nom : {name}, Price : {price}");
    }
}

class Customer
{
    public string firstName;
    public string lastName;
    public string email;

    public void setCustomer(string fn, string ln, string e)
    {
        this.firstName = fn;
        this.lastName = ln;
        this.email = e;
    }

    public void getCustomer()
    {
        Console.WriteLine($"Prenom : {firstName}, Nom : {lastName}, Email : {email}");
    }
}

class Order
{

    private int OrderNumber;
    private int TotalAmount;
    private bool IsPaid;
    public int orderNumber 
    {
        get { return OrderNumber; }
        set { OrderNumber = value; }
    }
    public int totalAmount
    {
        get { return TotalAmount; }
        set { TotalAmount = value; }
    }
    public bool isPaid  
    {
        get { return IsPaid; }
        set { IsPaid = value; }
    }

// SETTER
    public void setOrder(int on, int ta, bool ip)
    {
        this.orderNumber = on;
        this.totalAmount = ta;
        this.isPaid = ip;
    }

//GETTER
    public void getOrder()
    {
        string paid = isPaid == true? "Oui" : "Non";
        Console.WriteLine($"Numéro de commande : {orderNumber}\nMontant total : {totalAmount}\nCommande payée : {paid}");
    }
}

class Item
{
    private string name;
    private int price;
    private int quantity;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public int Price
    {
        get { return price; }
        set { price = value; }
    }

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }
}

class Supplier
{
    private string name;
    private string city;
    private int phone;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public string City 
    {
        get { return city; }
        set { city = value; }
    }
    public int Phone 
    {
        get { return phone; }
        set { phone = value; }
    }
}

class Category
{
    private string name;
    private string description;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public string Description  
    {
        get { return description; }
        set { description = value; }
    }
}

class ProductId
{
    private int id = 1;
    private string name;
    private int price;

    public int ID
    {
        get {return id;}
    }
    public string Name
    {
        get {return name;}
        set {name=value;}
    }
    public int Price
    {
        get {return price;}
        set {price=value;}
    }
}
class Program
{
    static void Main(string[] args)
    {
        Product p1 = new Product();
        p1.setProduct("Laptop", 1200);
        p1.getProduct();

        Customer c1 = new Customer();
        c1.setCustomer("Alice", "Martin", "alice@email.com");
        c1.getCustomer();

        Order o1 = new Order();
        o1.orderNumber = 1001;
        o1.totalAmount = 350;
        o1.isPaid = true;
        Console.WriteLine($"Nom : {o1.orderNumber}, Prix : {o1.totalAmount}, Quantité : {o1.isPaid}");

        Item i1 = new Item();
        i1.Name = "Smartphone";
        i1.Price = 800;
        i1.Quantity = 25;
        Console.WriteLine($"Nom : {i1.Name}, Prix : {i1.Price}, Quantité : {i1.Quantity}");

        Supplier s1 = new Supplier();
        s1.Name = "TechSupply";
        s1.City = "Paris";
        s1.Phone = 0102030405;
        Console.WriteLine($"Nom du fournisseur : {s1.Name}, Ville : {s1.City}, Téléphone : {s1.Phone}");

        Category cat1 = new Category();
        cat1.Name = "Electronics";
        cat1.Description = "Electronic devices";
        Category cat2 = new Category();
        cat2.Name = "Books";
        cat2.Description = "Books and literature";
        Category cat3 = new Category();
        cat3.Name = "Clothing";
        cat3.Description = "Clothes and accessories";

        Console.WriteLine($"Name : {cat1.Name}, Description : {cat1.Description}");
        Console.WriteLine($"Name : {cat2.Name}, Description : {cat2.Description}");
        Console.WriteLine($"Name : {cat3.Name}, Description : {cat3.Description}");

        ProductId pi1 = new ProductId();
        pi1.Name =  "Tablet";
        pi1.Price = 600;
        Console.WriteLine($"ID du produit : {pi1.ID}, Nom : {pi1.Name}, Price : {pi1.Price}");

        //pi1.ID = 1;

    }
}
