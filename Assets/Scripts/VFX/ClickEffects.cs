using UnityEngine;

public class ClickEffects : MonoBehaviour
{
    public float lifeTime = 0.5f;
    public float scaleSpeed = 3f;

    private SpriteRenderer sr;
    private Color color;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        color = sr.color;
    }

    void Update()
    {
        transform.localScale += Vector3.one * scaleSpeed * Time.deltaTime;
        color.a -= Time.deltaTime * 2f;
        sr.color = color;

        if (color.a <= 0) Destroy(gameObject);
    }
}

