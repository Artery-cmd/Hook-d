using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class FishInventoryUI : MonoBehaviour
{
    [Header("References")]
    public EconomyManager economy;
    public Transform listContainer;
    public GameObject rowPrefab;

    private List<GameObject> rows = new List<GameObject>();

    void Update()
    {
        RefreshList();
    }

    void RefreshList()
    {
        Dictionary<Fish, int> fishCounts = economy.fishCounts;

        while (rows.Count < fishCounts.Count)
        {
            GameObject row = Instantiate(rowPrefab, listContainer);
            rows.Add(row);
        }
        for (int i = fishCounts.Count; i < rows.Count; i++)
            rows[i].SetActive(false);

        int idx = 0;
        foreach (var kvp in fishCounts)
        {
            GameObject row = rows[idx];
            row.SetActive(true);

            Image icon   = row.transform.Find("Icon").GetComponent<Image>();
            TMP_Text label = row.transform.Find("RowText").GetComponent<TMP_Text>();

            icon.sprite = kvp.Key.fishSprite;
            label.text  = $"(x{kvp.Value}): ${kvp.Key.baseValue * kvp.Value}";

            label.color = kvp.Key.rarity switch
            {
                Fish.FishRarity.Common    => Color.white,
                Fish.FishRarity.Rare      => new Color(0.991f, 1f, 1f),
                Fish.FishRarity.Epic      => new Color(0.6f, 0.2f, 1f),
                Fish.FishRarity.Legendary => new Color(1f, 0.81f, 0.25f),
                _                         => Color.white
            };

            idx++;
        }
    }
}
