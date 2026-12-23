using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusManager : MonoBehaviour
{
    public List<GameObject> bonusList = new List<GameObject>();

    private void OnEnable()
    {
        GameEvents.ShowBonusScreen += ShowBonusScreen;
    }

    private void OnDisable()
    {
        GameEvents.ShowBonusScreen -= ShowBonusScreen;
    }

    private void ShowBonusScreen(Config.SquareColor color)
    {
        GameObject targetObj = null;

        foreach (GameObject bonus in bonusList)
        {
            if (bonus != null && bonus.TryGetComponent(out Bonus bonusComp) && bonusComp.color == color)
            {
                targetObj = bonus;
                break;
            }
        }

        if (targetObj != null)
        {
            targetObj.SetActive(true);
            StartCoroutine(DeactivateBonus(targetObj));
        }
    }

    private IEnumerator DeactivateBonus(GameObject obj)
    {
        yield return new WaitForSeconds(2f);
        if (obj != null)
        {
            obj.SetActive(false);
        }
    }
}