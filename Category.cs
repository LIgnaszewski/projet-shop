using System.Runtime.CompilerServices;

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

    public Category() {}
    public Category(string name, string description)
    {
        this.name = name;
        this.description = description;
    }
}