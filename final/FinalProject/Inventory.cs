namespace DungeonAdventure;

public class Inventory
{
    private List<Item> _items;

    public Inventory()
    {
        _items = new List<Item>();
    }

    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public void RemoveItem(string itemName)
    {
        Item item = FindItem(itemName);

        if (item != null)
        {
            _items.Remove(item);
        }
    }

    public void UseItem(string itemName, Player player)
    {
        Item item = FindItem(itemName);

        if (item == null)
        {
            Console.WriteLine("That item is not in your inventory.");
            return;
        }

        item.Use(player);
        _items.Remove(item);
    }

    public void DisplayItems()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Your inventory is empty.");
            return;
        }

        Console.Write("Inventory: ");
        for (int index = 0; index < _items.Count; index++)
        {
            Console.Write(_items[index].GetName());

            if (index < _items.Count - 1)
            {
                Console.Write(", ");
            }
        }

        Console.WriteLine();
    }

    private Item FindItem(string itemName)
    {
        for (int index = 0; index < _items.Count; index++)
        {
            if (_items[index].GetName().ToLower() == itemName.ToLower())
            {
                return _items[index];
            }
        }

        return null;
    }
}
