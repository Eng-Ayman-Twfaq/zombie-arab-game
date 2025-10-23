/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseCanvas;      // لوحة الإيقاف المؤقت
    public Button resumeButton;
    public Button restartButton;
    public Button quitButton;

    private bool isPaused = false;

    void Start()
    {
        if (pauseCanvas != null)
            pauseCanvas.SetActive(false); // مخفية عند البداية

        // ربط أزرار القائمة
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);

        if (restartButton != null)
            restartButton.onClick.AddListener(LoadPreviousScene); // تعديل هنا

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitToFirstScene);
    }

    void Update()
    {
        // مثال: الضغط على زر P لإظهار/إخفاء Pause Menu
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;

        if (pauseCanvas != null)
            pauseCanvas.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (pauseCanvas != null)
            pauseCanvas.SetActive(false);
    }

    // 🔹 تعديل زر "إعادة" للعودة إلى المشهد السابق
    public void LoadPreviousScene()
    {
        Time.timeScale = 1f;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int previousIndex = Mathf.Max(currentIndex - 1, 0); // تأكد أنه لا يقل عن 0

        SceneManager.LoadScene(previousIndex);
    }

    public void QuitToFirstScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // المشهد الأول
    }
}
