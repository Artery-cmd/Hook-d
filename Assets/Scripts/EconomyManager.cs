using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class EconomyManager : MonoBehaviour
{
    public InputAction sellFish;
    public int playerBalance = 100; // Useable Money
    public int playerWorth; // Value of fish when sold 

     // UI Images
    public Image fishImg;
    public Sprite emptySprite; 
    public Sprite fullSprite;
    public TMP_Text fishText; 
    public Image moneyImg;
    public TMP_Text moneyText;
    // Dictionary to store count for each fish type
    public Dictionary<Fish, int> fishCounts = new Dictionary<Fish, int>();
    public FishingManager fishingManager;
    void OnEnable()
    {
        sellFish.Enable();
    }
    void OnDisable()
    {
        sellFish.Disable();
    }
    void Update()
    {
        if (sellFish.triggered) SellFish();
        UpdateUI();

    }
    // Method to add caught fish to the economy
    public void AddCaughtFish(Fish fish)
    {
        if (fishCounts.ContainsKey(fish))
        {
            fishCounts[fish]++;
        }
        else fishCounts[fish] = 1;
        Debug.Log($"Caught {fishCounts[fish]} {fish.fishName} Fish(s) total");
    }
    public void AddPlayerCoins(int amount)
    {
        playerWorth += amount;
    }   
    
    public int GetFishCount(Fish fish)
    {
        return fishCounts.ContainsKey(fish) ? fishCounts[fish] : 0;
    }

    public int GetTotalFishCaught()
    {
        int total = 0;
        foreach (int count in fishCounts.Values)
        {
            total += count;
        }
        return total;
    }
    
    public void SellFish()
    {
        if(playerWorth == 0)
        {
            Debug.Log("No fish to sell!");
            return;
        }
        fishCounts.Clear();
        playerBalance += playerWorth;
        playerWorth = 0;
        Debug.Log($"Sold all fish. New Balance: {playerBalance} coins");
        fishingManager.text.gameObject.SetActive(false);
        fishingManager.text.gameObject.SetActive(true);
        fishingManager.text.text = $"Sold all fish! New Balance: <color=#6BFF9E>{playerBalance} coins</color>";
        ChangeImageEmpty();
    }
     public void ChangeImageFull()
    {
        fishImg.sprite = fullSprite;
    } 
     public void ChangeImageEmpty()
    {
        fishImg.sprite = emptySprite;
    } 
    public void UpdateUI()
    {
        if (playerWorth != 0) moneyText.text = $"{playerBalance.ToString()} ({playerWorth})";
        else moneyText.text = playerBalance.ToString();
       
        int totalFish = GetTotalFishCaught();
        fishText.text = totalFish.ToString();
        if (totalFish >= 7)
        {
            ChangeImageFull();
        }
    }
}

