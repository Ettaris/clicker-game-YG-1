using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;


[System.Serializable]
public class Data
{
    public Upgrade upgradeButton;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Data Data;

    [Header("Cash")]
    public TextMeshProUGUI cashText;
    private int totalCash = 10000;

    [Header("Click Power")]
    public int baseClickValue = 1;
    public int clickMultiplier = 1;

    [Header("Passive Items")]
    public List<PassiveItem> ownedItems = new List<PassiveItem>();

    public float incomeInterval = 1f; // how often to add income
    private float incomeTimer;

    private List<ItemData> items;

    public void SetAllNecessaryVariables()
    {
        cashText = FindObjectsByType<TextMeshProUGUI>(sortMode: FindObjectsSortMode.None).First(l => l.name == "CashUI");
        FindFirstObjectByType<UpgradeButton>().GetComponent<UpgradeButton>().SetUpgradeData();
    }

    private void Start()
    {
        UpdateUI();
        Data.upgradeButton = FindFirstObjectByType<UpgradeButton>().upgrade;
    }

    private void Update()
    {
        incomeTimer += Time.deltaTime;
        if (incomeTimer >= incomeInterval)
        {
            incomeTimer = 0f;
            AddPassiveIncome();
        }

        UpdateUI();

    }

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

    public void UpdateUI()
    {
        if (cashText)
            cashText.text = "$" + totalCash.ToString("F0");
    }

    public void AddCash(int cash)
    {
        totalCash += cash;
        UpdateUI();
    }

    public void AddPassiveIncome()
    {
        int totalIncome = 0;
        foreach (var item in ownedItems)
            totalIncome += item.GetIncomePerSecond();

        AddCash(totalIncome);
    }

    public void SpendCash(int amount)
    {
        totalCash -= amount;
        UpdateUI();
    }

    public int GetClickValue()
    {
        return baseClickValue * clickMultiplier;
    }



    public int GetCash() => totalCash;

    public int SetCash(int cash) => totalCash = cash;
}
