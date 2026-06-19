using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CarSelectPopup : MonoBehaviour
{
    [Header("Popup")]
    public GameObject modeSelectPanel;
    public CanvasGroup darkOverlay;
    public RectTransform window;
    public CanvasGroup windowCanvasGroup;

    [Header("Animation")]
    public float animationDuration = 0.25f;
    public Vector3 hiddenScale = new Vector3(0.85f, 0.85f, 1f);
    public Vector3 shownScale = Vector3.one;

    private bool isOpen = false;
    private bool isAnimating = false;

    void Start()
    {
        modeSelectPanel.SetActive(false);
        darkOverlay.alpha = 0f;
        windowCanvasGroup.alpha = 0f;
        window.localScale = hiddenScale;
    }

    public void OpenModeSelect()
    {
        if (isOpen || isAnimating) return;
        StartCoroutine(OpenRoutine());
    }

    public void CloseModeSelect()
    {
        if (!isOpen || isAnimating) return;
        StartCoroutine(CloseRoutine());
    }

    IEnumerator OpenRoutine()
    {
        isAnimating = true;
        isOpen = true;
        modeSelectPanel.SetActive(true);

        float time = 0f;

        while (time < animationDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / animationDuration;

            darkOverlay.alpha = Mathf.Lerp(0f, 0.75f, t);
            windowCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            window.localScale = Vector3.Lerp(hiddenScale, shownScale, t);

            yield return null;
        }

        darkOverlay.alpha = 0.75f;
        windowCanvasGroup.alpha = 1f;
        window.localScale = shownScale;

        isAnimating = false;
    }

    IEnumerator CloseRoutine()
    {
        isAnimating = true;

        float time = 0f;
        

        while (time < animationDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / animationDuration;

            darkOverlay.alpha = Mathf.Lerp(0.75f, 0f, t);
            windowCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            window.localScale = Vector3.Lerp(shownScale, hiddenScale, t);

            yield return null;
        }

        darkOverlay.alpha = 0f;
        windowCanvasGroup.alpha = 0f;
        window.localScale = hiddenScale;

        modeSelectPanel.SetActive(false);
        isOpen = false;
        isAnimating = false;
    }

    IEnumerator LoadSceneRoutine(string sceneName)
    {
        isAnimating = true;

        float time = 0f;

        while (time < animationDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / animationDuration;

            darkOverlay.alpha = Mathf.Lerp(0.75f, 1f, t);
            windowCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            window.localScale = Vector3.Lerp(shownScale, hiddenScale, t);

            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
    public void StartRace()
    {
        StartCoroutine(LoadSceneRoutine("RaceScene"));
    }
}
