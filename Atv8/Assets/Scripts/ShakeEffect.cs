using UnityEngine;
using UnityEngine.EventSystems;

public class ShakeEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;
    private Vector2 initialPosition;
    private bool isShaking = false;

    [Header("Configurações")]
    public float intensity = 5f;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        initialPosition = rectTransform.anchoredPosition;
    }

    void Update()
    {
        if (isShaking)
        {
            rectTransform.anchoredPosition = initialPosition + Random.insideUnitCircle * intensity;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        initialPosition = rectTransform.anchoredPosition;
        isShaking = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isShaking = false;
        rectTransform.anchoredPosition = initialPosition;
    }
}