using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartSceneManager : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 2f;

    void Start()
    {
        StartCoroutine(FadeLoop());
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            SceneManager.LoadScene("WalkAround");
    }

    IEnumerator FadeLoop()
    {
        while (true)
        {
            yield return StartCoroutine(FadeCanvas(0f, 1f)); // Fade in
            yield return new WaitForSeconds(fadeDuration/2);
            yield return StartCoroutine(FadeCanvas(1f, 0f)); // Fade out
            yield return new WaitForSeconds(fadeDuration/2);
        }
    }

    IEnumerator FadeCanvas(float start, float end)
    {
        float time = 0;
        while (time < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, end, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = end;
    }
}
