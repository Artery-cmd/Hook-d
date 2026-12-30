using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using TMPro;


public class PowerupManager : MonoBehaviour
{
    public Minigame minigame;
    public EconomyManager economy;
    public FishingManager fish;
    public List<Powerup> allPowerups; //List of all powerup ScriptableObjects
    public InputAction openShop; 
    public InputAction buyPowerup;
    public InputAction usePowerup;
    public List<Powerup> inventory;
    public List<Powerup> activePowerupList;
    public TMP_Text text;
    [SerializeField] private int activePowerups;
    [SerializeField] private bool specific = false;

    private int maxInvSpace = 7;
    private int maxActivePowerups = 5;  


    void OnEnable()
    {
        buyPowerup.Enable();
        openShop.Enable();
        usePowerup.Enable();
    }

    void OnDisable()
    {
        buyPowerup.Disable();
        openShop.Disable();
        usePowerup.Disable();   
    }
    void Update()
    {
        PowerupHandler();
    }

    private void PowerupHandler()
    {
        if (buyPowerup.triggered && allPowerups.Count > 0)
        { 
            var powerup = specific ? BuyPowerup() : RollPowerup();
           
            if (powerup == null)
            {
                return; // Exit if purchase failed
            }
            inventory.Add(powerup);

        }
        if (usePowerup.triggered)
        {
            if (inventory.Count == 0)
            {
                text.gameObject.SetActive(false); 
                text.gameObject.SetActive(true);
                text.text = "No powerups in inventory to use!";
                return;
            }
            UsePowerup(inventory[0]); 
        }
    }
    private Powerup BuyPowerup()
    {
        Powerup powerup = allPowerups[Random.Range(0, allPowerups.Count)]; // Random For now.
        // Check player has funds 
        if (economy.playerBalance < powerup.cost)
        {
            text.gameObject.SetActive(false); 
            text.gameObject.SetActive(true);
            text.text = "Not enough coins to purchase powerup!";
            return null; // Indicate failure
        } 
        else if (inventory.Count >= maxInvSpace)
        {   
            text.gameObject.SetActive(false); 
            text.gameObject.SetActive(true);
            text.text = "Inventory Full!";
            return null; // Exit if purchase failed or inventory is full
        }
        else 
        {
            economy.playerBalance -= powerup.cost; // Buy powerup
            text.gameObject.SetActive(false); 
            text.gameObject.SetActive(true);
            text.text = $"Purchased <color=#FF6B6B>{powerup.powerup}</color> for <color=#FF9EE0>{powerup.cost}</color> coins";
            return powerup;
        }
    }
    private Powerup RollPowerup()
    {
        Powerup powerup = allPowerups[Random.Range(0, allPowerups.Count)];
        int averageCost = (int) Mathf.Round(allPowerups.Sum(p => p.cost) / allPowerups.Count);
        if (economy.playerBalance < averageCost)
        {
            text.gameObject.SetActive(false); 
            text.gameObject.SetActive(true);
            text.text = "Not enough coins to acquire powerup!";
            return null; // Indicate failure
        }
        else if (inventory.Count >= maxInvSpace)
        {   
            text.gameObject.SetActive(false); 
            text.gameObject.SetActive(true);
            text.text = "Inventory Full!";
            return null; // Exit if purchase failed or inventory is full
        }
        else{
        economy.playerBalance -= averageCost; // Deduct average cost
        text.gameObject.SetActive(false); 
        text.gameObject.SetActive(true);
       text.text = $"Acquired Powerup: <color=#FF6B6B>{powerup.powerup}</color> for " +$"<color=#FF9EE0>{averageCost}</color> coins";
        return powerup;
        }
    }
    private void UsePowerup(Powerup powerup)
    {
        if (activePowerups >= maxActivePowerups)
        {
            text.gameObject.SetActive(false); 
            text.gameObject.SetActive(true);
            text.text = "Maximum active powerups reached!";
            return;
        }
        // Apply powerup effects here
        switch (powerup.powerup)
        {
            case Powerup.PowerupName.turboSpeed:
                minigame.AddSpeedStack();
                break;
            case Powerup.PowerupName.sizeBoost: 
                fish.AddSizeBoostStack(); 
                break;
            case Powerup.PowerupName.megaZone:
                minigame.successZoneMultiplier += 0.4f;
                break;
            case Powerup.PowerupName.bigBait:
                fish.rarityBoost += 0.15f;
                break;
            case Powerup.PowerupName.doubleValue:
                fish.fishValueBoost = true;
                break;
        // Negative powerups
            case Powerup.PowerupName.discount:
                fish.fishValueDecline = true;
                break;
            case Powerup.PowerupName.microZone:
                minigame.successZoneMultiplier -= 0.4f;
               break;
            case Powerup.PowerupName.trashFish:
                fish.rarityBoost -= 0.15f;
                break;
            case Powerup.PowerupName.slowMotion:
                minigame.RemoveSpeedStack();
                break;
            case Powerup.PowerupName.tinyCatch:
                fish.RemoveSizeBoostStack();
                break;
            default:
                Debug.Log("Unknown powerup type!");
                break;
        }   
        activePowerups++; // Increment active powerup count
        inventory.Remove(powerup);  // Remove from inventory + Add to active list
        activePowerupList.Add(powerup);
        text.gameObject.SetActive(true);
        text.text = $"Used Powerup: <color=#FF6B6B>{powerup.powerup}</color>. Active Powerups: <color=#6BFF9E>{activePowerups}</color>";
        StartCoroutine(Duration(powerup.duration, powerup));
    }
    public IEnumerator Duration(float duration, Powerup powerup)
    {
        yield return new WaitForSeconds(duration);
        activePowerups--;
        activePowerupList.Remove(powerup);
        revertPowerupEffects(powerup);
        text.gameObject.SetActive(false); 
        text.gameObject.SetActive(true);
        text.text = $"Powerup expired. Active Powerups: <color=#6BFF9E>{activePowerups}</color>";
    }
    private void revertPowerupEffects(Powerup powerup)
    {
        switch (powerup.powerup)
        {
            case Powerup.PowerupName.turboSpeed:
                minigame.RemoveSpeedStack();
                break;
            case Powerup.PowerupName.sizeBoost: 
                fish.RemoveSizeBoostStack(); // Revert size boost
                break;
            case Powerup.PowerupName.megaZone:
                minigame.successZoneMultiplier -= 0.4f;
                break;
            case Powerup.PowerupName.bigBait:
                fish.rarityBoost -= 0.15f;
                break;
            case Powerup.PowerupName.doubleValue:
                fish.fishValueBoost = false;
                break;
        // Negative powerups
            case Powerup.PowerupName.discount:
                fish.fishValueDecline = false;
                break;
            case Powerup.PowerupName.microZone:
                minigame.successZoneMultiplier += 0.4f;
                break;
            case Powerup.PowerupName.trashFish:
                fish.rarityBoost += 0.15f;
                break;
            case Powerup.PowerupName.slowMotion:
                minigame.AddSpeedStack();
                break;
            case Powerup.PowerupName.tinyCatch:
                fish.AddSizeBoostStack();
                break;
            default:
                Debug.Log("Unknown powerup type!");
                break;
        }   
    }
}

