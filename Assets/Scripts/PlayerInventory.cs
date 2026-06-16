using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    public InventoryUI inventoryUI;

    private Dictionary<string, int> items = new Dictionary<string, int>();

    private void Start()
    {
        if (inventoryUI == null)
        {
            inventoryUI = FindFirstObjectByType<InventoryUI>();
        }

        if (inventoryUI == null)
        {
            GameObject canvasObject = new GameObject("InventoryCanvas");
            inventoryUI = canvasObject.AddComponent<InventoryUI>();
            inventoryUI.CreateDefaultUI(this);
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            if (inventoryUI != null)
            {
                inventoryUI.ToggleInventory();
            }
            else
            {
                PrintInventory();
            }
        }
    }

    public void AddItem(string itemName, int amount)
    {
        if (items.ContainsKey(itemName))
        {
            items[itemName] += amount;
        }
        else
        {
            items.Add(itemName, amount);
        }

        Debug.Log("Inventory: " + itemName + " = " + items[itemName]);

        if (inventoryUI != null)
        {
            inventoryUI.UpdateInventoryText();
        }
    }

    public bool HasItem(string itemName, int amount)
    {
        return items.ContainsKey(itemName) && items[itemName] >= amount;
    }

    public void RemoveItem(string itemName, int amount)
    {
        if (!HasItem(itemName, amount))
        {
            return;
        }

        items[itemName] -= amount;

        if (items[itemName] <= 0)
        {
            items.Remove(itemName);
        }

        if (inventoryUI != null)
        {
            inventoryUI.UpdateInventoryText();
        }
    }

    public void PrintInventory()
    {
        Debug.Log("Inventory contents:");

        foreach (KeyValuePair<string, int> item in items)
        {
            Debug.Log(item.Key + " x" + item.Value);
        }
    }

    public string GetInventoryText()
    {
        if (items.Count == 0)
        {
            return "No items collected.";
        }

        StringBuilder builder = new StringBuilder();

        foreach (KeyValuePair<string, int> item in items)
        {
            builder.AppendLine(item.Key.ToUpper() + "        x" + item.Value);
        }

        return builder.ToString();
    }
}
