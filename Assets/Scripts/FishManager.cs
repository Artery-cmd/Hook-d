using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using TMPro;
public class FishingManager : MonoBehaviour
{
    [Header("Fish Database")]
    public List<Fish> allFish; //List of all fish ScriptableObjects
    
    [Header("Size Probabilities")]
    [Range(0f, 1f)] public float smallChance = 0.40f;
    [Range(0f, 1f)] public float mediumChance = 0.40f;
    [Range(0f, 1f)] public float largeChance = 0.15f;
    [Range(0f, 1f)] public float massiveChance = 0.05f;

    public Minigame minigame;
    public EconomyManager economyController;
    public TMP_Text text;

    private float baseSmall, baseMedium, baseLarge, baseMassive; // To store original chances for boosts
    private int sizeBoostStacks = 0; // Number of active size boost stacks
    public float rarityBoost = 0f; // Increased by certain powerups to boost size chances
    public bool fishValueBoost = false;
    public bool fishValueDecline = false;

    private void Awake()
    {
        baseSmall = smallChance;
        baseMedium = mediumChance;
        baseLarge = largeChance;
        baseMassive = massiveChance;

        //validate Economy Manager
        ValidateEconomyManager();

        // Validate that size chances sum to 1
        float total = smallChance + mediumChance + largeChance + massiveChance;
        if (Mathf.Abs(total - 1f) > 0.01f)
        {
            Debug.LogWarning("Size chances do not sum to 1! Normalizing...");
            Normalize();
        }
        //Using Events to access when player has successfully caught a fish
        minigame.onMinigameSuccess.AddListener(OnSuccess);
        minigame.onMinigameFail.AddListener(OnFail);
    }
    public (Fish fish, Fish.FishSize size, int value) CatchFish() //Returns a tuple with fish, size, and value
    {
        // Roll for which fish
        Fish caughtFish = RollForFish();
        
        // Roll for size
        Fish.FishSize size = RollForSize();
        
        // Calculate value
        int value = caughtFish.GetValue(size);
        if (fishValueBoost) value *= 2;
        if (fishValueDecline) value = (int)(value * 0.5f); 
        text.gameObject.SetActive(false); 
        text.gameObject.SetActive(true);
        text.text = $"Caught a <color=#FF6B6B>{size}</color> <color=#6BB5FF>{caughtFish.fishName}</color> Fish worth <color=#6BFF9E>{value}</color> coins!";
        // Add to player's economy
        economyController.AddCaughtFish(caughtFish);
        economyController.AddPlayerCoins(value);

        return (caughtFish, size, value);
    }
    
    private Fish RollForFish()
    {
        float totalWeight = allFish.Sum(f => f.catchWeight);
        float randomValue = Random.Range(0f, totalWeight);
        float finalWeight = Mathf.Clamp(randomValue + rarityBoost, 0f, totalWeight); // Apply rarity boost to make rarer fish more likely
        float cumulative = 0f;
        foreach (Fish fish in allFish)
        {
            cumulative += fish.catchWeight;
            if (finalWeight <= cumulative)
            {
                return fish;
            }
        }
        
        return allFish[0]; // Fallback
    }
    
    private Fish.FishSize RollForSize()
    {
        float roll = Random.Range(0f, 1f);
        
        if (roll < massiveChance)
            return Fish.FishSize.Massive;
        else if (roll < massiveChance + largeChance)
            return Fish.FishSize.Large;
        else if (roll < massiveChance + largeChance + mediumChance)
            return Fish.FishSize.Medium;    
        else
            return Fish.FishSize.Small;
    }
    private void OnSuccess()
    {
        var (fish, size, value) = CatchFish();
    }
    private void OnFail()
    {   
        text.gameObject.SetActive(false); 
        text.gameObject.SetActive(true);
        text.text = "The fish got away...";
    }
    private void ValidateEconomyManager()
    {
        if (economyController == null) Debug.LogError("EconomyManager not initialised!");
    }
       public void AddSizeBoostStack()
    {
        sizeBoostStacks++;
        RecalculateSizeChances();
    }
    public void RemoveSizeBoostStack()
    {
        sizeBoostStacks--;
        RecalculateSizeChances();
    }
   private void RecalculateSizeChances()
    {
    float bias = sizeBoostStacks * 0.075f; 
    // positive = buff, negative = debuff

       smallChance   = baseSmall   - bias;
       mediumChance  = baseMedium  - bias;
       largeChance   = baseLarge   + bias * 0.5f;
       massiveChance = baseMassive + bias * 0.5f;

       // Clamp to valid range
        smallChance   = Mathf.Clamp01(smallChance);
        mediumChance  = Mathf.Clamp01(mediumChance);
        largeChance   = Mathf.Clamp01(largeChance);
        massiveChance = Mathf.Clamp01(massiveChance);

    Normalize();
}

    private void Normalize()
    {

        float total = smallChance + mediumChance + largeChance + massiveChance;
        if (total <= 0f)
    {
        smallChance = 1f;
        mediumChance = largeChance = massiveChance = 0f;
        return;
    }

        smallChance /= total;
        mediumChance /= total;
        largeChance /= total;
        massiveChance /= total;
    }
   
}

