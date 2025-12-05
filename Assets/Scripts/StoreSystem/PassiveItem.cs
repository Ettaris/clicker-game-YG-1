using UnityEngine;

[System.Serializable]
public class PassiveItem
{
    public int index;
    public string itemName;
    public int baseCost = 50;
    public float costMultiplier = 1.2f;
    public int incomePerUnit = 2;
    public int quantity = 0;
    public GameObject monsterPrefab;
    public GameObject monsterOnScene;

    public float CurrentCost => baseCost * Mathf.Pow(costMultiplier, quantity);

    public void Buy()
    {
        quantity++;
        if (quantity > 0)
        {
            monsterOnScene.SetActive(true);
        }
    }

    public int GetIncomePerSecond()
    {
        return quantity * incomePerUnit;
    }

    public bool CanAfford()
    {
        return GameManager.Instance.GetCash() >= (int)CurrentCost;
    }

}

