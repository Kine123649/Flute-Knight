using UnityEngine;

public class FadeInUI : MonoBehaviour
{
    public CanvasGroup group;
    public float speed = 2f;
    public float delay = 0f;
    float timer = 0f;
    public float alphaSet=1f;

    void Start()
    {
        if (group == null)
            group = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < delay) return;

        if (group.alpha < alphaSet)
            group.alpha += Time.unscaledDeltaTime * speed;
    }
}