/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("References")]
    public EnemyHealthBar healthBar;   
    public GameObject bloodEffect;    
    public Animator anim;           

    private EnemySpawner spawner;     
    public float deathDelay = 2f;      

    public AudioSource audioSource;   // لتشغيل الصوت
    public AudioClip gunShotSound;    // ملف صوت اصابة الزومبي 
    public AudioClip dithShotSound;   
    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar == null)
            healthBar = GetComponentInChildren<EnemyHealthBar>();

        if (healthBar != null)
            healthBar.UpdateHealth(currentHealth, maxHealth);

        if (anim == null)
            anim = GetComponent<Animator>();
    }

    public void Initialize(EnemySpawner spawnerRef)
    {
        spawner = spawnerRef;
    }

    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;

        // 🔹 تحديث شريط الدم
        if (healthBar != null)
            healthBar.UpdateHealth(currentHealth, maxHealth);

        // تأثير الدم
        if (bloodEffect != null)
        {
            GameObject effect = Instantiate(bloodEffect, hitPoint, Quaternion.identity);
            Destroy(effect, 0.5f);
             if (audioSource && gunShotSound)
            audioSource.PlayOneShot(gunShotSound);
        }

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        Debug.Log("💀 العدو قُتل!");

        if (spawner != null)
            spawner.OnEnemyDied();

        
        if (anim != null)
        {
            anim.SetTrigger("dying");  
              
            if (audioSource && dithShotSound)
            audioSource.PlayOneShot(dithShotSound);
        }

        // إيقاف أي حركة للعدو 
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.isStopped = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // تدمير العدو بعد وقت الانتظار لمشاهدة أنيميشن الموت
        Destroy(gameObject, deathDelay);
    }
}
