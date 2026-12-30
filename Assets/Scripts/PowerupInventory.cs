using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class PowerupInventoryUI : MonoBehaviour
{
    [Header("References")]
    public PowerupManager powerup;
    public Transform listContainer;
    public GameObject rowPrefab;
    public TextMeshProUGUI emptyText;

    private List<GameObject> rows = new List<GameObject>();

    void Update()
    {
        RefreshList();
        if (powerup.inventory.Count == 0)
        {
            emptyText.gameObject.SetActive(true);
            return;
        }
        else
        {
            emptyText.gameObject.SetActive(false);
        }
    }

    void RefreshList()
    {
        List<Powerup> inventory = powerup.inventory;

        Dictionary<Powerup.PowerupName, (Powerup data, int count)> grouped = new();
        foreach (var p in inventory)
        {
            if (grouped.ContainsKey(p.powerup))
                grouped[p.powerup] = (p, grouped[p.powerup].count + 1);
            else
                grouped[p.powerup] = (p, 1);
        }

        while (rows.Count < grouped.Count)
        {
            GameObject row = Instantiate(rowPrefab, listContainer);
            rows.Add(row);
        }
        for (int i = grouped.Count; i < rows.Count; i++)
            rows[i].SetActive(false);

        int idx = 0;
        foreach (var kvp in grouped)
        {
            GameObject row = rows[idx];
            row.SetActive(true);

            TMP_Text label = row.transform.Find("RowText").GetComponent<TMP_Text>();
            label.text = $"{kvp.Value.data.powerup} (x{kvp.Value.count})";
            label.color = kvp.Value.data.type == Powerup.PowerupType.Negative
                ? Color.red
                : Color.green;

            idx++;
        }
        
    }
}
