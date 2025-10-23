/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("UI")]
    public Image healthBarFill;  
    public GameObject gameOverCanvas; 
    public Text gameOverText;          

    [Header("Effects")]
    public GameObject bloodEffect; 

    [Header("Audio Settings")]

    public AudioSource audioSource;   
    public AudioClip playerHitSound;    
    public AudioClip playerDeathSound;    
    private bool isDead = false;
    private Animator anim;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
             anim = GetComponent<Animator>(); 
        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false); 
    }

    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        if (isDead) return; 

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        //  تشغيل تأثير الدم
        if (bloodEffect != null)
        {
            GameObject effect = Instantiate(bloodEffect, hitPoint, Quaternion.identity);
            // تشغيل صوت اصابة اللاعب
                if (audioSource && playerHitSound)
                audioSource.PlayOneShot(playerHitSound);
            Destroy(effect, 0.5f);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = currentHealth / maxHealth;
    }

    void Die()
{
    if (isDead) return;
    isDead = true;

    Debug.Log("💀 اللاعب مات!");

    // تشغيل أنيميشن الموت
    if (anim != null)
    {
            anim.SetTrigger("dying"); 
              
            if (audioSource && playerDeathSound)
            audioSource.PlayOneShot(playerDeathSound);
    }

    
    if (gameOverCanvas != null)
    {
        StartCoroutine(ShowGameOverCanvas(1f)); 
    }

   
}

IEnumerator ShowGameOverCanvas(float delay)
{
    yield return new WaitForSecondsRealtime(delay); 
    if (gameOverCanvas != null)
        gameOverCanvas.SetActive(true);

    if (gameOverText != null)
        gameOverText.text = "GameOver";

   
    Time.timeScale = 0f;
}


   
    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("🚪 خروج من اللعبة");
        Application.Quit();
    }
}
