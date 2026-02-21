using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GreenGlowEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button button;
    private Color originalColor;

    void Start()
    {
        button = GetComponent<Button>();
        originalColor = button.image.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        button.image.color = Color.green;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        button.image.color = originalColor;
    }
}