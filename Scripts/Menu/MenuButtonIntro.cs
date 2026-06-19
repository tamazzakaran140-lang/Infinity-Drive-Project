using System.Collections;
using UnityEngine;

public class MenuButtonIntro : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public RectTransform targetRect;

    public float delay = 0f;
    public float fadeSpeed = 6f;
    public float scaleSpeed = 8f;

    public Vector3 hiddenScale = new Vector3(0.8f, 0.8f, 1f);
    public Vector3 shownScale = Vector3.one;

    private void Awake()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        if (targetRect != null)
            targetRect.localScale = hiddenScale;
    }

    private void OnEnable()
    {
        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        yield return new WaitForSeconds(delay);

        while (canvasGroup != null && canvasGroup.alpha < 0.99f)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 1f, Time.deltaTime * fadeSpeed);

            if (targetRect != null)
            {
                targetRect.localScale = Vector3.Lerp(
                    targetRect.localScale,
                    shownScale,
                    Time.deltaTime * scaleSpeed
                );
            }

            yield return null;
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        if (targetRect != null)
            targetRect.localScale = shownScale;
    }
}
