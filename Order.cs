using System.Diagnostics.Contracts;

class Order
{

    private int OrderNumber;
    private int TotalAmount;
    private bool IsPaid;
    private Customer customer;
    private List<Product> products;
    private static int nextId = 1;
    private int id;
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

    public Customer Customer
    {
        get { return customer; }
        set { customer = value; }
    }

    public List<Product> Products
    {
        get {return products;}
        set {products = value;}
    }

    public void addProduct(Product product)
    {
        products.Add(product);
    }

    public Order() {id = nextId++;}
    public Order(int orderNumber, int totalAmount, bool isPaid, Customer customer, List<Product> products)
    {
        this.orderNumber = orderNumber;
        this.totalAmount = totalAmount;
        this.isPaid = isPaid;
        this.Customer = customer;
        this.Products = products;
        id = nextId++;
    }

    public void displayProducts()
    {
        Console.WriteLine("Liste des produits : ");
        foreach(Product p in products)
        {
            Console.WriteLine($"- {p.name}");
        }
    }

    public double CalculateTotal()
    {

        double total = 0;
        foreach(Product p in products)
        {
            total += p.price;
        }

        return total;
    }
}