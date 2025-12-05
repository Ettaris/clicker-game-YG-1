using UnityEngine;

public class ClickManager2D : MonoBehaviour
{
    public LayerMask clickableLayer;
    private Vector2 textSpawnPoint;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, Mathf.Epsilon, clickableLayer);

            if (hit.collider != null)
            {
                var clickable = hit.collider.GetComponent<IClickable>();
                if (clickable != null)
                {
                    clickable.OnClicked();
                    textSpawnPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    VFXManager.Instance.SpawnFloatingText(textSpawnPoint, "+" + GameManager.Instance.GetClickValue() + "$");
                    SFXManager.Instance.PlaySound("click");
                }
            }
        }
    }
}