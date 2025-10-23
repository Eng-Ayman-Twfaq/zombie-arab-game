using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    [Header("UI References")]
    public Text storyText;
    public GameObject loadingPanel;
    public Image loadingBarFill;   // الجزء الملون لشريط التحميل
    public Text loadingText;
    public CanvasGroup loadingCanvasGroup; // لتأثير Fade-in

    [Header("Audio")]
    public AudioSource voiceAudio;

    [Header("Settings")]
    public string nextSceneName = "SampleScene";
    public float typingSpeed = 0.04f;
    public float fadeSpeed = 2f; // سرعة تأثير Fade-in
    public Gradient loadingGradient; // لتغيير لون الشريط تدريجيًا

    void Start()
    {
        if (loadingPanel != null)
            loadingPanel.SetActive(false);

        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        string story = "I finally woke up... No one is here, only silence... and the smell of death everywhere.\n" +
                       "I must move now, before they find me... the zombies won't wait.";

        storyText.text = "";
        voiceAudio.Play();

        // كتابة النص تدريجيًا
        foreach (char c in story)
        {
            storyText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(1f); // فترة قصيرة بعد النص

        // إخفاء النص التقديمي
        storyText.gameObject.SetActive(false);

        // بدء شاشة التحميل مع Fade-in
        StartCoroutine(ShowLoadingPanel());
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator ShowLoadingPanel()
    {
        loadingPanel.SetActive(true);
        loadingCanvasGroup.alpha = 0f;

        // تأثير Fade-in تدريجي
        while (loadingCanvasGroup.alpha < 1f)
        {
            loadingCanvasGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        loadingCanvasGroup.alpha = 1f;
    }

    IEnumerator LoadSceneAsync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextSceneName);
        operation.allowSceneActivation = false;

        float displayedProgress = 0f;

        while (!operation.isDone)
        {
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // تحريك الشريط تدريجيًا بسلاسة
            displayedProgress = Mathf.Lerp(displayedProgress, targetProgress, Time.deltaTime * 2f);

            if (loadingBarFill != null)
            {
                loadingBarFill.fillAmount = displayedProgress;
                if (loadingGradient != null)
                    loadingBarFill.color = loadingGradient.Evaluate(displayedProgress);
            }

            if (loadingText != null)
                loadingText.text = "Loading... " + (int)(displayedProgress * 100) + "%";

            if (operation.progress >= 0.9f && displayedProgress >= 0.99f)
            {
                yield return new WaitForSeconds(0.3f); // لحظة لإظهار الشريط بالكامل
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
