class Customer
{
    public string firstName;
    public string lastName;
    public string email;
    private static int nextId = 1;
    private int id;

    public void setCustomer(string fn, string ln, string e)
    {
        this.firstName = fn;
        this.lastName = ln;
        this.email = e;
    }

    public Customer() { id = nextId++;}
    public Customer(string firstName, string lastName, string email)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.email = email;
        id = nextId++;
    }

    public int getID()
    {
        return id;
    }

    public void getCustomer()
    {
        Console.WriteLine($"Prenom : {firstName}, Nom : {lastName}, Email : {email}");
    }
}