/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneNavigator : MonoBehaviour
{
    [Header("UI Loading")]
    public GameObject loadingPanel;      // لوحة التحميل
    public Image loadingBarFill;         // الجزء الملون لشريط التحميل
    public Text loadingText;             // نص النسبة المئوية
    public CanvasGroup loadingCanvasGroup; // لتأثير Fade-in
    public Gradient loadingGradient;     // تدرج لوني للشريط

    [Header("Fade Settings")]
    public float fadeSpeed = 2f;

    void Start()
    {
        // تأكد أن اللوحة مخفية في البداية
        if (loadingPanel != null)
            loadingPanel.SetActive(false);
    }

    // الانتقال إلى المشهد التالي
    public void NextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        StartCoroutine(LoadSceneAsync(currentIndex + 1));
    }

    // الانتقال إلى المشهد السابق
    public void PreviousScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentIndex > 0)
        {
            StartCoroutine(LoadSceneAsync(currentIndex - 1));
        }
    }

    // الانتقال إلى المشهد الأول
    public void GoToFirstScene()
    {
        StartCoroutine(LoadSceneAsync(0));
    }

    IEnumerator LoadSceneAsync(int sceneIndex)
    {
        // تفعيل اللوحة المخفية
        loadingPanel.SetActive(true);
        loadingCanvasGroup.alpha = 0f;

        // Fade-in تدريجي
        while (loadingCanvasGroup.alpha < 1f)
        {
            loadingCanvasGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        loadingCanvasGroup.alpha = 1f;

        // بدء تحميل المشهد
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;

        float displayedProgress = 0f;

        while (!operation.isDone)
        {
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);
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
                yield return new WaitForSeconds(0.3f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
