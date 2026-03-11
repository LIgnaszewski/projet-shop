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

    public Customer() {}
    public Customer(string firstName, string lastName, string email)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.email = email;
    }

    public void getCustomer()
    {
        Console.WriteLine($"Prenom : {firstName}, Nom : {lastName}, Email : {email}");
    }
}