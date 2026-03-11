class Order
{

    private int OrderNumber;
    private int TotalAmount;
    private bool IsPaid;
    private Customer customer;
    private List<Product> products;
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
        get {return Products;}
        set {products = value;}
    }

    public Order() {}
    public Order(int orderNumber, int totalAmount, bool isPaid, Customer customer, List<Product> products)
    {
        this.orderNumber = orderNumber;
        this.totalAmount = totalAmount;
        this.isPaid = isPaid;
        this.Customer = customer;
        this.Products = products;
    }
}