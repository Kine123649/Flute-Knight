using UnityEngine;

public class BeatRing : MonoBehaviour
{
    public AnimationCurve scaleCurve;
    public AnimationCurve alphaCurve;

    private double startTime;
    private float duration;

    private Vector3 startScale = Vector3.one * 2.5f;
    private Vector3 endScale = Vector3.one * 0.8f;

    private SpriteRenderer sr;

    public void Init(float beatDuration)
    {
        duration = beatDuration;
        startTime = AudioSettings.dspTime;

        sr = GetComponent<SpriteRenderer>();

        transform.localScale = startScale;
    }

    void Update()
    {
        double elapsed = AudioSettings.dspTime - startTime;
        float t = (float)(elapsed / duration);

        transform.localScale =
            Vector3.LerpUnclamped(startScale, endScale, scaleCurve.Evaluate(t));

        Color c = sr.color;
        c.a = alphaCurve.Evaluate(t);
        sr.color = c;

        if (t >= 1f)
            Destroy(gameObject);
    }
}