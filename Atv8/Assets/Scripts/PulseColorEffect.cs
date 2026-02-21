using UnityEngine;
using UnityEngine.UI;

public class PulseColorEffect : MonoBehaviour
{
    private Image img;
    public Color targetColor = Color.yellow;
    private Color originalColor;
    public float speed = 2f;

    void Start()
    {
        img = GetComponent<Image>();
        originalColor = img.color;
    }

    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        img.color = Color.Lerp(originalColor, targetColor, t);
    }
}