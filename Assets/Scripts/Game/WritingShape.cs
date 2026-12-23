using System.Collections;
using UnityEngine;

public class WritingShape : MonoBehaviour
{
    [SerializeField] private float targetScale = 0.14f;
    [SerializeField] private float displayDuration = 1.2f;

    private Coroutine _animRoutine;

    private void OnEnable()
    {
        if (_animRoutine != null) StopCoroutine(_animRoutine);
        _animRoutine = StartCoroutine(PlayPopAnimation());
    }

    private IEnumerator PlayPopAnimation()
    {
        transform.localScale = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        // 1. Pop-in dengan efek overshoot
        float t = 0f;
        float popInTime = 0.25f;
        while (t < popInTime)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / popInTime);
            float overshoot = 1f + Mathf.Sin(p * Mathf.PI) * 0.25f;
            float s = Mathf.Lerp(0f, targetScale, p) * overshoot;
            transform.localScale = new Vector3(s, s, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(p * Mathf.PI * 2f) * 5f);
            yield return null;
        }

        // 2. Tahan sambil goyang halus (wiggle)
        float holdTime = Mathf.Max(0.2f, displayDuration - 0.5f);
        t = 0f;
        while (t < holdTime)
        {
            t += Time.deltaTime;
            float angle = Mathf.Sin(t * 14f) * 4f * (1f - t / holdTime);
            transform.localScale = new Vector3(targetScale, targetScale, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        // 3. Mengecil hingga hilang
        t = 0f;
        float popOutTime = 0.25f;
        while (t < popOutTime)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / popOutTime);
            float s = Mathf.Lerp(targetScale, 0f, p * p);
            transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        DeactivateWriting();
    }

    public void DeactivateWriting()
    {
        gameObject.SetActive(false);
    }
}