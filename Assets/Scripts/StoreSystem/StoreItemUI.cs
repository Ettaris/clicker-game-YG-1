using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreItemUI : MonoBehaviour
{
    public PassiveItem item;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI quantityText;
    public TextMeshProUGUI incomeText;
    public Button buyButton;

    void Start()
    {
        buyButton.onClick.AddListener(BuyItem);
        UpdateUI();
    }

    void Update()
    {
        buyButton.interactable = item.CanAfford();
    }

    void BuyItem()
    {
        if (!item.CanAfford()) return;

        GameManager.Instance.SpendCash((int)item.CurrentCost);
        item.Buy();

        if (!GameManager.Instance.ownedItems.Contains(item))
            GameManager.Instance.ownedItems.Add(item);

        UpdateUI();
    }

    void UpdateUI()
    {
        nameText.text = item.itemName;
        costText.text = "$" + item.CurrentCost.ToString("F0");
        quantityText.text = "x" + item.quantity;
        incomeText.text = "+" + item.GetIncomePerSecond().ToString("F1") + "/s";
    }
}
