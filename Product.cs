using System.Runtime.Loader;

class Product
{

    private Supplier supplier;
    private static int nextId = 1;

    private int id;

    public string name;
    public double price;

    public void setProduct(string name, double price, Supplier supplier)
    {
        this.name = name;
        this.price = price;
        this.supplier = supplier;
    }

    public void getProduct()
    {
        Console.WriteLine($"Nom : {name}, Price : {price}");
    }

    public Supplier getSupplier()
    {
        return supplier;
    }

    public Product() { id = nextId++;}
    public Product(string name, double price)
    {
        this.name = name;
        this.price = price;
    }

    public int getID()
    {
        return id;
    }
}