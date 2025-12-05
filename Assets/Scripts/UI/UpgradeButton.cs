using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    public Upgrade upgrade;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI levelText;
    public Button buyButton;

    void Start()
    {
        buyButton.onClick.AddListener(OnBuy);
        UpdateUI();
    }

    void Update()
    {
        buyButton.interactable = upgrade.CanAfford();
    }

    void OnBuy()
    {
        if (upgrade.CanAfford())
        {
            upgrade.Buy();
            UpdateUI();
            SFXManager.Instance.PlaySound("upgradeButton");
        }
    }

    void UpdateUI()
    {
        nameText.text = upgrade.upgradeName;
        costText.text = "$" + upgrade.CurrentCost.ToString("F0");
        levelText.text = "Lv. " + upgrade.level;
    }

    public void SetUpgradeData()
    {
        this.upgrade = GameManager.Instance.Data.upgradeButton;
        Debug.Log(GameManager.Instance.Data.upgradeButton);
        UpdateUI();
    }

}
