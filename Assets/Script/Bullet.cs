/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 25f;
    public float destroyTime = 3f;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    private void OnTriggerEnter(Collider other)
{
    Enemy enemy = other.GetComponent<Enemy>();
    if (enemy != null)
    {
        
        Vector3 hitPoint = other.ClosestPoint(transform.position);
        enemy.TakeDamage(damage, hitPoint);

        // تدمير الرصاصة
        Destroy(gameObject);
    }
}

    // private void OnTriggerEnter(Collider other)
    // {
    //     Enemy enemy = other.GetComponent<Enemy>();
    //     if (enemy != null)
    //     {
    //         enemy.TakeDamage(damage);
    //         Debug.Log("💥 الرصاصة أصابت " + other.name + " وسببت ضرر " + damage);
    //     }

    //     Destroy(gameObject);
    // }
}
