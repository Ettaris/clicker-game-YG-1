using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreManager : MonoBehaviour
{
    public static StoreManager Instance;

    public StoreItemUI storeItemPrefab;
    public Transform storeParent;
    public PassiveItem[] itemsForSale;
    
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        SetAllMonstersAndData();
    }

    public void SetAllNecessaryVariables()
    {
        storeParent = FindObjectsByType<VerticalLayoutGroup>(sortMode: FindObjectsSortMode.None).First(l => l.name == "Content").transform;
        SetAllMonstersAndData();
    }

    public void SetAllMonstersAndData()
    {
        foreach (var item in itemsForSale)
        {
            var ui = Instantiate(storeItemPrefab, storeParent);
            ui.item = item;
            //Debug.Log(FindObjectsByType<EdgeCollider2D>(FindObjectsInactive.Include, sortMode: FindObjectsSortMode.None));
            ui.item.monsterOnScene = FindObjectsByType<EdgeCollider2D>(FindObjectsInactive.Include, sortMode: FindObjectsSortMode.None).First(l => l.gameObject.name == "Position" + ui.item.index).gameObject;
            if (ui.item.quantity > 0) ui.item.monsterOnScene.SetActive(true);
        }
    }
}

