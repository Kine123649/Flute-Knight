using TMPro;
using UnityEngine;

public class RatePopup : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float lifetime = 0.6f;

    private TextMeshPro text;
    private Color startColor;
    private float timer;

    void Awake()
    {
        text = GetComponent<TextMeshPro>();
        startColor = text.color;
    }

    public void Setup(string message, Color color)
    {
        text.text = message;
        text.color = color;
        startColor = color;
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        timer += Time.deltaTime;
        float t = timer / lifetime;

        text.color = new Color(
            startColor.r,
            startColor.g,
            startColor.b,
            1 - t
        );

        if (timer >= lifetime)
            Destroy(gameObject);
    }
}