using System.Collections.Generic; // Behövs för att kunna använda List<>
using UnityEngine;

// ": MonoBehaviour" gör att du kan dra skriptet till ett GameObject i Unity
public class inventoryskript : MonoBehaviour
{
    // Tala om vilken typ listan ska hålla inom < > och avsluta med ()
    public List<Item> playerInventory = new List<Item>();
    public List<Item> playerequipt = new List<Item>()
    {

    };

    playeratakskript playeratakskript;
   

    void Start()
    {
        // Skapa ett svärd och lägg till det i inventoryt för att testa
        Sword ironSword = new Sword("Järnsvärd", 15);
        AddItem(ironSword);

        // Testa att använda föremålet
        playerInventory[0].Use();
    }

    public void AddItem(Item newItem)
    {
        playerInventory.Add(newItem);
        Debug.Log("Plockade upp: " + newItem.name);
    }

    public void RemoveItem(Item itemToRemove)
    {
        if (playerInventory.Contains(itemToRemove))
        {
            playerInventory.Remove(itemToRemove);
            Debug.Log("Tog bort: " + itemToRemove.name);
        }
    }
}

// Lägg Item och Sword utanför inventoryskript så att andra skript också kommer åt dem
public abstract class Item
{
    public string name;
    public string type;
    public int damechMulti;

    // Konstruktor: körs när ett nytt föremål skapas
    public Item(string itemName, string itemType)
    {
        name = itemName;
        type = itemType;
    }

    // Alla föremål som ärver från Item måste bestämma vad som händer när de används
    public abstract void Use();
}

public class Sword : Item
{
    public int damage;

    // ": base(...)" skickar namn och typ vidare till Item
    public Sword(string itemName, int swordDamage) : base(itemName, "Vapen")
    {
        
    }

    public override void Use()
    {
       
    }
}