using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuController : MonoBehaviour
{
    public RectTransform settingScreen;
    public Button settingsButton;
    public float openWidth = 700f;
    public float duration = 0.35f;

    private bool _isOpen = false;
    private bool _isAnimating = false;

    private void Start()
    {
        if (settingScreen != null)
        {
            settingScreen.sizeDelta = new Vector2(0f, settingScreen.sizeDelta.y);
            settingScreen.gameObject.SetActive(false);
        }
    }

    public void ToggleSettings()
    {
        if (_isAnimating) return;
        StartCoroutine(AnimateSettings(!_isOpen));
    }

    private IEnumerator AnimateSettings(bool open)
    {
        _isAnimating = true;
        if (settingsButton != null) settingsButton.interactable = false;

        if (open && settingScreen != null)
        {
            settingScreen.gameObject.SetActive(true);
        }

        float startWidth = open ? 0f : openWidth;
        float targetWidth = open ? openWidth : 0f;
        float startAngle = open ? 0f : 360f;
        float targetAngle = open ? 360f : 0f;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Smooth cubic ease-out
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            if (settingScreen != null)
            {
                float w = Mathf.Lerp(startWidth, targetWidth, eased);
                settingScreen.sizeDelta = new Vector2(w, settingScreen.sizeDelta.y);
            }

            if (settingsButton != null)
            {
                float angle = Mathf.Lerp(startAngle, targetAngle, eased);
                settingsButton.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            yield return null;
        }

        if (settingScreen != null)
        {
            settingScreen.sizeDelta = new Vector2(targetWidth, settingScreen.sizeDelta.y);
            if (!open) settingScreen.gameObject.SetActive(false);
        }

        if (settingsButton != null)
        {
            settingsButton.transform.localRotation = Quaternion.identity;
            settingsButton.interactable = true;
        }

        _isOpen = open;
        _isAnimating = false;
    }
}