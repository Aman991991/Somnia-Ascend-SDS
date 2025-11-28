using UnityEngine;
using UnityEngine.UI;
using TMPro; // only if you're using TextMeshPro

public class SmoothSlider : MonoBehaviour
{
    public Slider progressSlider;
    public TMP_Text progressText; // use Text if not TMP_Text
    public float speed = 0.5f; // adjust to make it faster/slower

    private void OnEnable()
    {
        progressSlider.value = 0;
        StartCoroutine(FillSlider());
    }

    private System.Collections.IEnumerator FillSlider()
    {
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * speed;
            progressSlider.value = progress;
            progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
            yield return null;
        }

        // make sure it ends exactly at 1
        progressSlider.value = 1f;
        progressText.text = "100%";
    }
}
