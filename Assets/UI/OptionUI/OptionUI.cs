using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OptionUI : MonoBehaviour
{
    public GameObject selfPanel;
    public GameObject ingamePanel;
    public Slider volumeSlider;
    public AudioSource music;

    void Start()
    {
        selfPanel.SetActive(false);

        volumeSlider.value = music.volume;
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        selfPanel.SetActive(!selfPanel.activeSelf);
        ingamePanel.SetActive(!ingamePanel.activeSelf);
    }

    public void SetVolume(float v)
    {
        music.volume = v;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }
}