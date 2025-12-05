using UnityEngine;
using UnityEngine.EventSystems;

public class ClickableObject : MonoBehaviour, IClickable
{
    public int cashPerClick { get; private set; } = 1;

    public void OnClicked()
    {
        cashPerClick = GameManager.Instance.GetClickValue();
        GameManager.Instance.AddCash(cashPerClick);

        // Optional: feedback
        Debug.Log("Clicked! +" + cashPerClick);
    }

}
