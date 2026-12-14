
// here we do not define a budget limit, but we do define a constant integer variable called budgetLimit and set it to 1000. This variable is then passed as an argument to the ShoppingList constructor when creating a new instance of the ShoppingList class. The budget limit is used to determine whether or not an item can be added to the shopping list based on its price.
const int budgetLimit = 1000;
ShoppingList list = new ShoppingList("items.txt", budgetLimit);
list.Load();
// here we enter an infinite loop that displays a menu of options to the user and prompts them to make a selection. The loop continues until the user chooses to exit the program by selecting option 5. Inside the loop, we use a series of if-else statements to handle each menu option and perform the corresponding actions, such as adding or removing items from the shopping list, saving the list to a file, or searching for an item by name.
while (true)
{
    Console.WriteLine();
    list.Print();
    Console.WriteLine();
    Console.WriteLine("1. Lägg till vara");
    Console.WriteLine("2. Ta bort vara");
    Console.WriteLine("3. Spara");
    Console.WriteLine("4. Sök vara");
    Console.WriteLine("5. Avsluta");
    Console.Write("Välj: ");

    string choiceText = Console.ReadLine();

    if (choiceText == null)
    {
        break;
    }

    if (!int.TryParse(choiceText, out int choice))
    {
        Console.WriteLine("Ange ett giltigt nummer från menyn.");
        continue;
    }

    if (choice == 1)
    {
        Console.Write("Namn: ");
        string name = Console.ReadLine();
        Console.Write("Pris: ");
        string priceText = Console.ReadLine();

        if (!int.TryParse(priceText, out int price))
        {
            Console.WriteLine("Ange priset som ett heltal.");
            continue;
        }

        try
        {
            Item item = new Item(name, price);

            if (list.Add(item))
            {
                Console.WriteLine("Varan lades till.");
            }
            else
            {
                Console.WriteLine($"Varan lades inte till eftersom budgettaket är {budgetLimit} kr.");
            }
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine($"Ogiltigt pris: {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ogiltigt namn: {exception.Message}");
        }
    }
    else if (choice == 2)
    {
        Console.Write("Nummer: ");
        string numberText = Console.ReadLine();

        if (!int.TryParse(numberText, out int number))
        {
            Console.WriteLine("Ange ett giltigt heltal.");
            continue;
        }

        if (!list.RemoveAt(number))
        {
            Console.WriteLine("Det numret finns inte i listan.");
        }
        else
        {
            Console.WriteLine("Varan togs bort.");
        }
    }
    else if (choice == 3)
    {
        list.Save();
    }
    else if (choice == 4)
    {
        Console.Write("Namn att söka efter: ");
        string wanted = Console.ReadLine();
        Item found = list.Find(wanted);

        if (found == null)
        {
            Console.WriteLine("Varan finns inte i listan.");
        }
        else
        {
            Console.WriteLine($"Hittade: {found}");
        }
    }
    else if (choice == 5)
    {
        break;
    }
    else
    {
        Console.WriteLine("Välj ett nummer från menyn.");
    }
}
