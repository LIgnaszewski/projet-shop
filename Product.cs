class Product
{

    private Supplier supplier;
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

    public Product() {}
    public Product(string name, double price)
    {
        this.name = name;
        this.price = price;
    }
}