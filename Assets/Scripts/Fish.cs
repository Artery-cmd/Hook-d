using UnityEngine;

[CreateAssetMenu(fileName = "Fish", menuName = "ScriptableObjects/Fish", order = 1)]
public class Fish : ScriptableObject
{
    [Header("Basic Info")]
    public string fishName;
    public Sprite fishSprite;
    [TextArea] public string description;

    [Header("Properties")]
    public FishRarity rarity;
    public int baseValue;

    [Header("Catch Weight")]
    [Range(0f, 1f)] public float catchWeight;

    public enum FishRarity { Common, Rare, Epic, Legendary }
    public enum FishSize { Small, Medium, Large, Massive }

    public int GetValue(FishSize size)
    {
        float sizeMultiplier = size switch
        {
            FishSize.Small => 0.75f,
            FishSize.Medium => 1.0f,
            FishSize.Large => 1.5f,
            FishSize.Massive => 3.0f,
            _ => 1.0f
        };

        return Mathf.RoundToInt(baseValue * sizeMultiplier);
    }
}
