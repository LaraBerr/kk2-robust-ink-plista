class Item
{

    public string Name { get; }
    public int Price { get; }
    // here we define the constructor for the Item class, which takes a name and a price as parameters. We also perform validation to ensure that the name is not empty and the price is not negative. If either of these conditions is not met, we throw an appropriate exception.
    public Item(string name, int price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }

        Name = name;
        Price = price;
    }
    // here we ovverride the ToString method to provide a string representation of the Item object. This method returns a string that includes the name and price of the item, formatted as "Name - Price kr".
    public override string ToString()
    {
        return $"{Name} - {Price} kr";
    }
}
