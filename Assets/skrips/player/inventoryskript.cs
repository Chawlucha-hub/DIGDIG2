using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Behövs för att kunna styra Button i kod
using TMPro;

public class inventoryskript : MonoBehaviour
{
    public List<GameObject> playerInventory = new List<GameObject>();
    public List<GameObject> playerequipt = new List<GameObject>();

    [Header("UI-kopplingar")]
    public Transform contentParent; // Dra in Scroll View -> Viewport -> Content hit
    public GameObject itemPrefab;   // Dra in din rad-prefab hit

    playeratakskript playeratakskript;

    void Start()
    {
        UpdateUI();
    }

    public void AddItem(GameObject newItem)
    {
        playerInventory.Add(newItem);
        Debug.Log("Plockade upp: " + newItem.name);
        UpdateUI();
    }

    public void RemoveItem(GameObject itemToRemove)
    {
        if (playerInventory.Contains(itemToRemove))
        {
            playerInventory.Remove(itemToRemove);
            Debug.Log("Tog bort: " + itemToRemove.name);
            UpdateUI();
        }
    }

    public void EquipItem(GameObject itemToEquip)
    {
        if (playerInventory.Contains(itemToEquip))
        {
            // Valfritt: Om spelaren bara får ha ETT föremål utrustat åt gången,
            // avkommentera raderna nedan för att skicka tillbaka det gamla till inventoryt:
            /*
            if (playerequipt.Count > 0)
            {
                playerInventory.Add(playerequipt[0]);
                playerequipt.Clear();
            }
            */

            playerInventory.Remove(itemToEquip);
            playerequipt.Add(itemToEquip);

            Debug.Log("Utrustade: " + itemToEquip.name);
            UpdateUI(); // Ritar om listan så det utrustade föremålet försvinner därifrån
        }
    }

    public void UpdateUI()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        foreach (GameObject item in playerInventory)
        {
            if (item == null) continue;

            GameObject row = Instantiate(itemPrefab, contentParent);
            TMP_Text label = row.GetComponentInChildren<TMP_Text>();

            if (label != null)
            {
                label.text = item.name.Replace("(Clone)", "");
            }

            // Hämta Button-komponenten på raden och koppla klicket till just detta föremål
            Button button = row.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => EquipItem(item));
            }
        }
    }
}