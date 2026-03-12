using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class LevelController : MonoBehaviour
{
    public GameObject[] sheets;

    int index = 0;

    void Start()
    {
        ShowSheet(index);
    }

    void ShowSheet(int i)
    {
        for(int j=0;j<sheets.Length;j++)
            sheets[j].SetActive(j == i);
    }

    public void Next()
    {
        if(index < sheets.Length-1)
        {
            index++;
            ShowSheet(index);
        }
    }

    public void Prev()
    {
        if(index > 0)
        {
            index--;
            ShowSheet(index);
        }
    }

    public void Play(){
        SceneManager.LoadScene(sheets[index].name);
    }

    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }
}