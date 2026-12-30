using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Powerup", menuName = "ScriptableObjects/Powerup", order = 2)]
public class Powerup : ScriptableObject
{
    public enum PowerupType { Positive, Negative }

    [Header("Basic Info")]
    public PowerupName powerup;
    public Sprite icon;
    [TextArea] public string description;
    public int cost;
    [Header("Properties")]
    public PowerupType type; // Positive or Negative
    public float duration = 10f; // How long it lasts   

    public enum PowerupName {
     turboSpeed, // Faster Marker Movement -
     sizeBoost, // Fish are Bigger -
     megaZone, // Bigger Success Zone -
     bigBait, // Bigger Chance for Higher rarity fish -
     doubleValue, // Fish are Worth More -
     microZone, // Smaller Success Zone
     trashFish, // Fish Catch Rarity Reduced
     slowMotion, // Slow Marker Movement
     tinyCatch, // Fish are smaller
     discount // Fish caught are worth less
     }

    
}