using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject howToPlayGuide;
    public void LoadJourney()
    {
        GameData.mode = Gamemode.Journey;
        SceneManager.LoadScene("Game"); 
    }
     public void LoadOnline()
    {
        GameData.mode = Gamemode.Online;
        SceneManager.LoadScene("OnlineMenu"); 
    }
     public void LoadEndless()
    {
        GameData.mode = Gamemode.Endless;
        SceneManager.LoadScene("Game");  
    }
    public void LoadPlay()
    {
        GameData.mode = Gamemode.Menu;
        SceneManager.LoadScene("PlayMenu");
    }
    public void LoadSettings()
    {
        GameData.mode = Gamemode.Menu;
        SceneManager.LoadScene("SettingsMenu");
    }
    public void LoadMenu()
    {
        GameData.mode = Gamemode.Menu;
        SceneManager.LoadScene("MainMenu");
    }       
    public void QuitGame()
    {
        Application.Quit();
    }
    
    private void Update()
    {
        if (GameData.mode == Gamemode.Journey && !GameData.guideSeen || GameData.mode == Gamemode.Endless && !GameData.guideSeen)
        {
            //Display HowToPlay guide
            howToPlayGuide.SetActive(true);
            GameData.guideSeen = true;
            StartCoroutine(HideGuideAfterDelay(5f)); // Hide after 5 seconds
            Time.timeScale = 0f; // Pause game while guide is shown
        }
    }
    private System.Collections.IEnumerator HideGuideAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        howToPlayGuide.SetActive(false);
        Time.timeScale = 1f; // Resume game after guide is hidden
    }
}

