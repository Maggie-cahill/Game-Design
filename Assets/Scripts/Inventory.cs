using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<string> requiredItems = new List<string> {"Note", "Keycard", "Helicopter Keys"};
   private readonly HashSet<string> items = new HashSet<string>();

   public int CollectedCount
    {
        get
        {
            int count = 0;
            foreach (string item in requiredItems)
            {
                if(items.Contains(item)) count++;
            }

            return count;
        }
    }

    public int RequiredCount => requiredItems.Count;
    public bool HasAllItems => CollectedCount == RequiredCount;

    public bool Has(string itemName)
    {
        return items.Contains(itemName);
    }

    public void Add(string itemName)
    {
        items.Add(itemName);
    }
}
