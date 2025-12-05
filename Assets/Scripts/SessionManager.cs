using UnityEngine;
using System.Collections.Generic;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance;

    [Header("Session Data")]
    public int playerCash;
    public List<ItemData> itemStates = new List<ItemData>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveFromGame(GameManager gm)
    {
        playerCash = gm.GetCash();

        itemStates.Clear();
        foreach (var item in gm.ownedItems)
        {
            itemStates.Add(new ItemData
            {
                name = item.itemName,
                quantity = item.quantity
            });
        }
    }

    public void LoadIntoGame(GameManager gm, PassiveItem[] allItems)
    {
        gm.SetCash(playerCash);
        gm.ownedItems.Clear();

        foreach (var saved in itemStates)
        {
            foreach (var item in allItems)
            {
                if (item.itemName == saved.name)
                {
                    item.quantity = saved.quantity;
                    if (item.quantity > 0)
                        gm.ownedItems.Add(item);
                }
            }
        }

        gm.UpdateUI();
    }
}

[System.Serializable]
public class ItemData
{
    public string name;
    public int quantity;
}

