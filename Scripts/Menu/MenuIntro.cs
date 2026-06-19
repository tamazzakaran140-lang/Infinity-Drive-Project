using UnityEngine;
using UnityEngine.UI;

public class MenuIntro : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeSpeed = 2f;

    private void Start()
    {
        canvasGroup.alpha = 0;
    }

    private void Update()
    {
        if (canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += Time.deltaTime * fadeSpeed;
        }
    }
}
