using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;

public class FlashingEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image img;
    private bool isHovering = false;

    void Start()
    {
        img = GetComponent<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        StartCoroutine(FlashRoutine());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        img.enabled = true;
    }

    IEnumerator FlashRoutine()
    {
        while (isHovering)
        {
            img.enabled = !img.enabled;
            yield return new WaitForSeconds(0.1f);
        }
        img.enabled = true;
    }
}