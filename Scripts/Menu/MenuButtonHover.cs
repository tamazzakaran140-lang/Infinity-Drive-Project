using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Vector3 normalScale = Vector3.one;
    public Vector3 hoverScale = new Vector3(1.08f, 1.08f, 1f);
    public float speed = 8f;

    public Color normalColor = new Color32(10, 10, 20, 220);
    public Color hoverColor = new Color32(30, 20, 60, 255);

    public Color glowColor = new Color32(0, 212, 255, 255);

    public float normalGlowAlpha = 0.35f;
    public float hoverGlowAlpha = 1f;

    public float normalGlowSize = 2f;
    public float hoverGlowSize = 4f;

    private Vector3 targetScale;
    private Image buttonImage;
    private Outline outline;
    private bool isHovered;

    private void Start()
    {
        targetScale = normalScale;
        transform.localScale = normalScale;

        buttonImage = GetComponent<Image>();
        outline = GetComponent<Outline>();

        if (buttonImage != null)
            buttonImage.color = normalColor;

        if (outline != null)
        {
            Color startGlow = glowColor;
            startGlow.a = normalGlowAlpha;
            outline.effectColor = startGlow;
            outline.effectDistance = new Vector2(normalGlowSize, normalGlowSize);
        }
    }

    private void Update()
    {
        targetScale = isHovered ? hoverScale : normalScale;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * speed
        );

        if (buttonImage != null)
        {
            buttonImage.color = Color.Lerp(
                buttonImage.color,
                isHovered ? hoverColor : normalColor,
                Time.deltaTime * speed
            );
        }

        if (outline != null)
        {
            float targetAlpha = isHovered ? hoverGlowAlpha : normalGlowAlpha;
            float targetSize = isHovered ? hoverGlowSize : normalGlowSize;

            Color currentColor = outline.effectColor;
            currentColor.a = Mathf.Lerp(currentColor.a, targetAlpha, Time.deltaTime * speed);
            outline.effectColor = currentColor;

            outline.effectDistance = Vector2.Lerp(
                outline.effectDistance,
                new Vector2(targetSize, targetSize),
                Time.deltaTime * speed
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }
}