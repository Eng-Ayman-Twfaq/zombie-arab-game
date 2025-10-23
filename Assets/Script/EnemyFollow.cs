/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    [Header("References")]
    public Transform target;
    private NavMeshAgent agent;
    private Animator anim;

    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 120f;   

    [Header("Attack Settings")]
    public float attackDistance = 2f;    
    public float attackRate = 1f;        
    private float nextAttackTime = 0f;

    [Header("Damage Settings")]
    public float damage = 10f;        
    public GameObject playerObject;   

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        if (!target)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj) target = playerObj.transform;
        }

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.angularSpeed = rotationSpeed;
            agent.stoppingDistance = attackDistance; // توقف قبل الاصطدام باللاعب
        }

        // إذا لم يتم تعيين اللاعب يدويًا
    if (playerObject == null)
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerObject = playerObj;
        }
        else
        {
            Debug.LogWarning("⚠️ لا يوجد كائن Player في المشهد!");
        }
    }
    }

    void Update()
    {
        if (!target || agent == null || anim == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance > attackDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);

            anim.SetBool("walk", true);
            anim.SetBool("idle", false);
        }
        else
        {
            agent.isStopped = true;

            anim.SetBool("walk", false);
            anim.SetBool("idle", true);

           
            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

  

void Attack()
{
    anim.SetTrigger("attack");

    if (playerObject != null)
    {
        PlayerHealth playerHealth = playerObject.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
           
            Vector3 hitPoint = playerObject.transform.position + Vector3.up * 1f;
            playerHealth.TakeDamage(damage, hitPoint);
        }
    }
    else
    {
        Debug.LogWarning("⚠️ playerObject غير معين في EnemyFollow.");
    }
}

}
