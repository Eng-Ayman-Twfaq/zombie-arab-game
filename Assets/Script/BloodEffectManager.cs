/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;

public class BloodEffectManager : MonoBehaviour
{
    public static BloodEffectManager instance;
    public GameObject bloodEffectPrefab; 

    void Awake()
    {
        instance = this;
    }

    public void SpawnEffect(Vector3 position)
    {
        if (bloodEffectPrefab != null)
        {
            GameObject effect = Instantiate(bloodEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 2f); 
        }
    }
}
