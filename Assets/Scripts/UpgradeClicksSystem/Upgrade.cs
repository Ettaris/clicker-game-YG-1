using UnityEngine;

[System.Serializable]
public class Upgrade
{
    public string upgradeName;
    public int baseCost = 10;
    public float costMultiplier = 2;
    public int powerIncrease = 1;
    public int level = 0;

    public float CurrentCost => baseCost * Mathf.Pow(costMultiplier, level);

    public void Buy()
    {
        GameManager.Instance.clickMultiplier += powerIncrease;
        GameManager.Instance.SpendCash((int)CurrentCost);
        level++;
        Debug.Log(CurrentCost.ToString());
        Debug.Log(Mathf.Pow(costMultiplier, level));
        Debug.Log(level);
    }

    public bool CanAfford()
    {
        return GameManager.Instance.GetCash() >= (int)CurrentCost;
    }

    public void SetData()
    {

    }
}

