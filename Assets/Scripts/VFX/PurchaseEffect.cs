using UnityEngine;

public class PurchaseEffect : MonoBehaviour
{
    public float duration = 0.6f;
    private float time;
    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        time += Time.deltaTime;
        float scale = 1 + Mathf.Sin(time * Mathf.PI * 2) * 0.2f;
        transform.localScale = startScale * scale;

        if (time > duration)
            Destroy(gameObject);
    }
}
