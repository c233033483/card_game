using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float fadeTime = 0.5f;

    public void FadeOut() => StartCoroutine(Do(0f, 1f));
    public void FadeIn()  => StartCoroutine(Do(1f, 0f));

    private IEnumerator Do(float from, float to)
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            Color c = image.color;
            c.a = Mathf.Lerp(from, to, t / fadeTime);
            image.color = c;
            yield return null;
        }
    }
}