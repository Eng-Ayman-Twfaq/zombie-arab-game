/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Image healthBarImage; // الصورة الملونة
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCam)
            transform.LookAt(transform.position + mainCam.transform.forward);
    }

    public void UpdateHealth(float current, float max)
    {
        if (healthBarImage == null) return;

        float ratio = Mathf.Clamp01(current / max);

        // غيّر الشفافية بناءً على النسبة
        Color c = healthBarImage.color;
        c.a = Mathf.Lerp(0f, 1f, ratio); // كل ما قلّ الدم، قلّت الشفافية
        healthBarImage.color = c;
    }
}
