using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum Gamemode 
    {
        Menu,
        Journey,
        Online,
        Endless
    }
public class GameManager : MonoBehaviour
{
    public Gamemode currentGamemode;
    private bool timerOn, countdownOn;
    public int pass = 1;
    
    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI powerupText;
    public PowerupManager powerup;
    private float gameTime;
    private float timeLeft = 300f;
    private bool pauseTimer;
    public GameObject pauseMenu;
    public GameObject winScreen;
    public EconomyManager economy;
    
    [Header("Pass Settings")]
    public int baseCost = 200;
    private int currentCost;
    public TextMeshProUGUI passChange;
    public TextMeshProUGUI moneyGoalText;
    private int passMax = 5;

    
    public InputAction pauseAction;
    void Awake()
    {
        pauseAction.Enable();
    }
    void OnEnable()
    {
        pauseAction.Enable();
    }
    void OnDisable()
    {
        pauseAction.Disable();
    }
    private void Start()
    {
        SetGamemode();  
    }
    private void Update()
    {
        if (!pauseTimer)
        {
            gameTime += Time.deltaTime;
            timeLeft -= Time.deltaTime;
            UpdateTimer();
        }
        if (pauseAction.triggered)
        {
            if(pauseTimer) UnPause();
            else Pause();
        }
        UpdateLevel();
        UpdatePowerups();
    }
    private void UpdateTimer()
    {
        if (!pauseTimer)
        {
            if (timerOn) // eg 0 -> 100
            {
                int minutes = Mathf.FloorToInt(gameTime / 60f);
                int seconds = Mathf.FloorToInt(gameTime % 60f);
                if (minutes < 1) timerText.text = $"TIME: {seconds}s";
                else timerText.text = $"TIME: {minutes}m {seconds}s";
            }
            if (countdownOn) // eg 100 -> 0 
            {
                int minutes = Mathf.FloorToInt(timeLeft / 60f);
                int seconds = Mathf.FloorToInt(timeLeft % 60f);
                if (minutes < 1) timerText.text = $"TIME LEFT: {seconds}s";
                else timerText.text = $"TIME LEFT: {minutes}m {seconds}s";
            }
        }
    }
    private void UpdateLevel()
    {
        levelText.text = $"PASS: {pass}";
        
        currentCost = baseCost * pass;
        if  (economy.playerBalance >= currentCost) 
        {
            economy.playerBalance -= currentCost;
            pass += 1; 
            DisplayPassChange(); 
        }
        moneyGoalText.text = $"${currentCost}";
        if (currentGamemode == Gamemode.Journey)
        {
            if (pass > passMax) 
            {
                pass = passMax; 
                winScreen.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }
    private void UpdatePowerups()
    { 
        powerupText.text = powerup.inventory.Count.ToString(); 
    }
    public void PauseTimer()
    {
        pauseTimer = true;
    }
    private void SetGamemode()
    {
        currentGamemode = GameData.mode;
        Time.timeScale = 1f;
        switch (currentGamemode)
        {
            case Gamemode.Journey:
                timerOn = true;
                countdownOn = false;
                pass = 1; 
                break;
            
            case Gamemode.Online:
                timerOn = true;
                countdownOn = false;
                pass = 0;
                break;

            case Gamemode.Endless:
                timerOn = false;
                countdownOn = true;
                pass = 1;
                break;  
        }
    }
    public void Pause()
    {
            Time.timeScale = 0f;
            pauseMenu.gameObject.SetActive(true);
            pauseTimer = true;
    }
    public void UnPause()
    {
            Time.timeScale = 1f;
            pauseMenu.gameObject.SetActive(false);
            pauseTimer = false;
    }
    private void DisplayPassChange()
    {
        passChange.gameObject.SetActive(true);
    }
}
