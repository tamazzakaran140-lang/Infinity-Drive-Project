using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ExitPopupAnimator : MonoBehaviour
{
    public CanvasGroup overlayGroup;
    public CanvasGroup windowGroup;
    public RectTransform windowTransform;

    public float fadeSpeed = 6f;
    public float scaleSpeed = 8f;

    private Vector3 hiddenScale = new Vector3(0.85f, 0.85f, 1f);
    private Vector3 shownScale = Vector3.one;

    private bool isShowing;

    private void OnEnable()
    {
        if (overlayGroup != null)
            overlayGroup.alpha = 0f;

        if (windowGroup != null)
            windowGroup.alpha = 0f;

        if (windowTransform != null)
            windowTransform.localScale = hiddenScale;

        isShowing = true;
    }

    private void Update()
    {
        if (!isShowing) return;

        if (overlayGroup != null)
            overlayGroup.alpha = Mathf.Lerp(overlayGroup.alpha, 1f, Time.deltaTime * fadeSpeed);

        if (windowGroup != null)
            windowGroup.alpha = Mathf.Lerp(windowGroup.alpha, 1f, Time.deltaTime * fadeSpeed);

        if (windowTransform != null)
            windowTransform.localScale = Vector3.Lerp(windowTransform.localScale, shownScale, Time.deltaTime * scaleSpeed);
    }

    public void HidePopup()
    {
        StartCoroutine(HideRoutine());
    }

    private IEnumerator HideRoutine()
    {
        isShowing = false;

        while ((overlayGroup != null && overlayGroup.alpha > 0.01f) ||
               (windowGroup != null && windowGroup.alpha > 0.01f))
        {
            if (overlayGroup != null)
                overlayGroup.alpha = Mathf.Lerp(overlayGroup.alpha, 0f, Time.deltaTime * fadeSpeed);

            if (windowGroup != null)
                windowGroup.alpha = Mathf.Lerp(windowGroup.alpha, 0f, Time.deltaTime * fadeSpeed);

            if (windowTransform != null)
                windowTransform.localScale = Vector3.Lerp(windowTransform.localScale, hiddenScale, Time.deltaTime * scaleSpeed);

            yield return null;
        }

        gameObject.SetActive(false);
    }
}