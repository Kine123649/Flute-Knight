using UnityEngine;

public class PrepareAndAttack : MonoBehaviour
{   
    public AnimationCurve scaleCurve;
    public Strike attackCircle;

    private double startTime;
    private float duration;

    private Vector3 startScale = Vector3.one * 0.3f;
    private Vector3 endScale = Vector3.one * 1.1f;


    public void Init(float beatDuration)
    {
        duration = beatDuration;
        startTime = AudioSettings.dspTime;
        transform.localScale = startScale;
    }

    void Update()
    {
        double elapsed = AudioSettings.dspTime - startTime;
        float t = (float)(elapsed / duration);
        transform.Rotate(0,0,45*Time.deltaTime);
        transform.localScale =
            Vector3.LerpUnclamped(startScale, endScale, scaleCurve.Evaluate(t));

        if (t >= 1f){
            attackCircle.Attack(duration/2);
            Destroy(gameObject);
        }
    }
}
