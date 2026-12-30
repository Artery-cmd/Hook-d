using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;

public class TextManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private TMP_Text text; 
    private float fadeDuration = 0.7f;
    public Color normalColor;
    public Color hoverColor;
    public int modeNo;
    public MenuManager menu;
    public GameManager game;
    public SettingsMenu SettingsMenu;
    private string originalText;
    public bool fadeOut;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        text.color = normalColor;
        originalText = text.text;

    }
    void OnEnable()
    {
        text.text = originalText;
        Color c = text.color;
        c.a = 0f; // start invisible
        text.color = c; 
        
        StopAllCoroutines();
        StartCoroutine(FadeIn());
    }
    IEnumerator FadeIn()
    {
         float time = 0;
        Color c = text.color;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(0,1, time/fadeDuration);
            text.color = c;
            yield return null;
        }
        c.a = 1f;
        text.color = c;
        if (fadeOut)
        {
            yield return new WaitForSeconds(1f); // delay
            StartCoroutine(FadeOut());
        }
    }
    public IEnumerator FadeOut()
    {
        float time = 0;
        Color c = text.color;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(1, 0, time / fadeDuration);
            text.color = c;
            yield return null;
        }
        c.a = 0f;
        text.color = c;
        text.gameObject.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        Color c = hoverColor;
        c.a = text.color.a; // preserve current alpha
        text.color = c;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        Color c = normalColor;
        c.a = text.color.a;
        text.color = c;
        if (modeNo == 11) // Special case for "Reset Progress" button to not reset text on hover exit
            return;
        text.text = originalText;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        switch (modeNo)
        {
            case 1:
                menu.LoadJourney();
                break;
            case 2: 
                menu.LoadOnline();
                break;
            case 3: 
                menu.LoadEndless();
                break;
            case 4: 
                menu.LoadPlay();
                break;
            case 5: 
                menu.LoadSettings();
                break;
            case 6: 
                menu.QuitGame();
                break;
            case 7:
                game.Pause();
                 break;
            case 8:
                game.UnPause();
                 return; // Don't strike through "Pause" text
            case 9:
                menu.LoadPlay();
                break;
            case 10:
                SettingsMenu.Apply();
                break;
            case 11:  // No strikethrough
                return;
        }
        text.text = $"<s>{originalText}</s>"; 
        text.color = hoverColor;
        
    }
}

