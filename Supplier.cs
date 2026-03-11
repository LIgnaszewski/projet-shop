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

    public Supplier() {}
    public Supplier(string name, string city, int phone)
    {
        this.name = name;
        this.city = city;
        this.phone = phone;
    }
}