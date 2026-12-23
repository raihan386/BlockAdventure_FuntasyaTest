using System.Collections.Generic;
using UnityEngine;

public class CongratulationWritings : MonoBehaviour
{
    public List<GameObject> writings = new List<GameObject>();

    private void OnEnable()
    {
        GameEvents.ShowCongratulationWritings += ShowCongratulationWritings;
    }

    private void OnDisable()
    {
        GameEvents.ShowCongratulationWritings -= ShowCongratulationWritings;
    }

    private void ShowCongratulationWritings()
    {
        if (writings == null || writings.Count == 0) return;

        foreach (GameObject w in writings)
        {
            if (w != null && w.activeSelf) w.SetActive(false);
        }

        int index = Random.Range(0, writings.Count);
        writings[index].SetActive(true);
    }
}