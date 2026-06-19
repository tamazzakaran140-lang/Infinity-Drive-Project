using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeFromBlack : MonoBehaviour
{
    public Image blackImage;
    public float fadeSpeed = 1.5f;
    public float delay = 0.5f;

    private bool startFade = false;

    void Start()
    {
        StartCoroutine(StartFade());
    }

    IEnumerator StartFade()
    {
        yield return new WaitForSeconds(delay);
        startFade = true;
    }

    void Update()
    {
        if (startFade && blackImage.color.a > 0)
        {
            Color c = blackImage.color;
            c.a -= Time.deltaTime * fadeSpeed;
            blackImage.color = c;
        }
    }
}