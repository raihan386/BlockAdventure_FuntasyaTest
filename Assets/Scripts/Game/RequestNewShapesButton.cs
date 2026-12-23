using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RequestNewShapesButton : MonoBehaviour
{
    public int numberOfRequests = 3;
    public TMP_Text numberText;

    private int _currentNumberOfRequests;
    private Button _button;
    private bool _isLocked;

    private void Start()
    {
        _currentNumberOfRequests = numberOfRequests;
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnButtonDown);
        UpdateNumberText();
        Unlock();
    }

    private void OnButtonDown()
    {
        if (_isLocked) return;

        _currentNumberOfRequests--;
        GameEvents.RequestNewShapes?.Invoke();
        GameEvents.CheckIfPlayerLost?.Invoke();

        UpdateNumberText();

        if (_currentNumberOfRequests <= 0)
        {
            Lock();
        }
    }

    private void UpdateNumberText()
    {
        if (numberText != null)
        {
            numberText.text = _currentNumberOfRequests.ToString();
        }
    }

    private void Lock()
    {
        _isLocked = true;
        _button.interactable = false;
    }

    private void Unlock()
    {
        _isLocked = false;
        _button.interactable = true;
    }
}