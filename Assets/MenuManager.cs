using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public GameObject MainMenuPanel;
    public GameObject SettingsPanel;
    public TMP_Text TitleText;
    public Slider VolumeSlider;
    public Toggle FullScreenToggle;

    void Start(){
        VolumeSlider.SetValueWithoutNotify(AudioListener.volume);
        FullScreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }
    public void PlayGame(){
        SceneManager.LoadScene("SampleScene");
    }
    public void OpenSettings(){
        TitleText.enabled =false;
        MainMenuPanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }
    public void CloseSettings(){
        TitleText.enabled = true;
        MainMenuPanel.SetActive(true);
        SettingsPanel.SetActive(false);
    }
    public void SetVolume(float volume){
        AudioListener.volume = volume;
    }
    public void SetFullscreen(bool isFullscreen){
    Debug.Log("Fullscreen toggle called: " + isFullscreen);

    if (isFullscreen)
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Screen.fullScreen = true;
    }
    else
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.fullScreen = false;
    }

    Debug.Log("Current fullscreen mode: " + Screen.fullScreenMode);
    }
}
