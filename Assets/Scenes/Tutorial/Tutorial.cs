using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    public GameObject firstPage;
    public GameObject secondPage;
    
    public void Start(){
        firstPage.SetActive(true);
        secondPage.SetActive(false);
    }
    public void Back()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    
    public void Next()
    {
        firstPage.SetActive(false);
        secondPage.SetActive(true);;
    }
}