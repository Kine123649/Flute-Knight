using UnityEngine;


public class HarmonyUI : MonoBehaviour
{
    public float spinSpeed;
    public SpriteRenderer[] colorShow;
    Color[] chordColors = new Color[]
    {
        new Color(1f, 1f, 1f, 0.8f),      
        new Color(1f,0.3f,0.3f),  // I
        new Color(1f,0.6f,0.2f),  // II
        new Color(1f,1f,0.3f),    // III
        new Color(0.3f,1f,0.3f),  // IV
        new Color(0.3f,0.8f,1f),  // V
        new Color(0.6f,0.3f,1f),  // VI
        new Color(1f,0.3f,1f)     // VII
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
    }

    public void showColor(int id, int stt){
        colorShow[stt].color=chordColors[id];
    }

    public void clearColor(){
        for (int i=0; i<4; i++){
            colorShow[i].color = chordColors[0];
        }
    }

}
