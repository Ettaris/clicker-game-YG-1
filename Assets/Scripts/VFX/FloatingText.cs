using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float fadeSpeed = 1.5f;

    private TextMeshPro textMesh;
    private Color color;

    void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
        color = textMesh.color;
    }

    public void SetText(string text)
    {
        textMesh.text = text;
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        color.a -= fadeSpeed * Time.deltaTime;
        textMesh.color = color;

        if (color.a <= 0) Destroy(gameObject);
    }
}
