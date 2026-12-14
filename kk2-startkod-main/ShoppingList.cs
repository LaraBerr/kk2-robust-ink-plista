// Holds the items and takes care of loading and saving them. 
class ShoppingList
{
    private readonly List<Item> items = new List<Item>();
    private readonly string path;
    private readonly int budgetLimit;
    // here we define the constructor for the ShoppingList class, which takes a file path and a budget limit as parameters. We perform validation to ensure that the path is not null or whitespace and that the budget limit is not negative. If either of these conditions is not met, we throw an ArgumentOutOfRangeException exception. We then assign the path and budget limit to the corresponding private fields of the class.
    public ShoppingList(string path, int budgetLimit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (budgetLimit < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(budgetLimit), "Budget cannot be negative.");
        }

        this.path = path;
        this.budgetLimit = budgetLimit;
    }
    //in this method, we define the Add method for the ShoppingList class, which takes an Item object as a parameter. We first check if the item is null and throw an ArgumentNullException if it is. We then check if the price of the item exceeds the remaining budget (budget limit minus the total price of items already in the list). If it does, we return false to indicate that the item cannot be added. Otherwise, we add the item to the list and return true to indicate that the item was successfully added. 
    public bool Add(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (item.Price > budgetLimit - Total())
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    //  Removes an item using the 1-based number shown to the user.
    public bool RemoveAt(int number)
    {
        if (number < 1 || number > items.Count)
        {
            return false;
        }

        items.RemoveAt(number - 1);
        return true;
    }

    // Calculates the total price of all items in the list. returns 0 if the list is empty. 
    public int Total()
    {
        int sum = 0;

        foreach (Item item in items)
        {
            sum += item.Price;
        }

        return sum;
    }

    // Looking up an item by its name. Returns null if there is no such item. returns the first item that matches the name, ignoring case. 
    public Item Find(string name)
    {
        foreach (Item item in items)
        {
            if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }

        return null;
    }
    // here we define the Print method for the ShoppingList class, which prints the items in the list to the console. We use a for loop to iterate through the items and print each item with its corresponding number (1-based index). After printing all the items, we also print the total price of the items in the list and the budget limit.
    public void Print()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }

        Console.WriteLine($"Totalt: {Total()} kr av {budgetLimit} kr");
    }

    // Writes one item per line, as "price;name". 
    // If the file cannot be written, an error message is printed to the console.
    public void Save()
    {
        List<string> lines = new List<string>();

        foreach (Item item in items)
        {
            lines.Add($"{item.Price};{item.Name}");
        }

        try
        {
            File.WriteAllLines(path, lines);
            Console.WriteLine("Listan är sparad.");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Listan kunde inte sparas: {exception.Message}");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Listan kunde inte sparas: {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Listan kunde inte sparas: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"Listan kunde inte sparas: {exception.Message}");
        }
    }

    // Reads the file back into the list. 
    // If the file cannot be read, an error message is printed to the console.

    public void Load()
    {
        string[] lines;

        try
        {
            lines = File.ReadAllLines(path);
        }
        catch (FileNotFoundException)
        {
            items.Clear();
            Console.WriteLine("Filen finns inte ännu. En tom lista startas.");
            return;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Listan kunde inte läsas: {exception.Message}");
            return;
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Listan kunde inte läsas: {exception.Message}");
            return;
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Listan kunde inte läsas: {exception.Message}");
            return;
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"Listan kunde inte läsas: {exception.Message}");
            return;
        }

        items.Clear();

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] parts = lines[i].Split(';', 2);

            if (parts.Length != 2 || !int.TryParse(parts[0], out int price))
            {
                Console.WriteLine($"Rad {i + 1} kunde inte läsas och hoppades över.");
                continue;
            }

            try
            {
                Item item = new Item(parts[1], price);

                if (!Add(item))
                {
                    Console.WriteLine($"Rad {i + 1} överskrider budgettaket och hoppades över.");
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"Rad {i + 1} innehåller ogiltiga värden och hoppades över.");
            }
        }
    }
}
