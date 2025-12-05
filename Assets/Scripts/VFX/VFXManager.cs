using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance;

    [Header("Prefabs")]
    public GameObject clickEffectPrefab;
    public GameObject purchaseEffectPrefab;
    public GameObject floatingTextPrefab;

    void Awake()
    {
        Instance = this;
    }

    public void SpawnClickEffect(Vector3 position)
    {
        Instantiate(clickEffectPrefab, position, Quaternion.identity);
    }

    public void SpawnPurchaseEffect(Vector3 position)
    {
        Instantiate(purchaseEffectPrefab, position, Quaternion.identity);
    }

    public void SpawnFloatingText(Vector3 position, string text)
    {
        var fx = Instantiate(floatingTextPrefab, position, Quaternion.identity);
        fx.GetComponent<FloatingText>().SetText(text);
    }
}

