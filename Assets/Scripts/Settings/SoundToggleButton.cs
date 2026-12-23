using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SoundToggleButton : MonoBehaviour
{
    public Image iconImage;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnToggle);
        RefreshVisual();
    }

    private void OnEnable()
    {
        RefreshVisual();
    }

    private void OnToggle()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ToggleMute();
        }
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (iconImage == null || SoundManager.Instance == null) return;
        Color c = iconImage.color;
        c.a = SoundManager.Instance.IsMuted ? 0.35f : 1f;
        iconImage.color = c;
    }
}