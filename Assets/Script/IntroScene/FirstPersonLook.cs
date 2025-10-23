using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    [Header("Camera Motion Settings")]
    public float rotationSpeed = 10f;     // سرعة الدوران
    public float rotationRange = 25f;     // أقصى زاوية يمين ويسار
    public float smoothness = 2f;         // سلاسة الحركة

    [Header("Camera Bobbing (Sway Effect)")]
    public float bobSpeed = 1f;           // سرعة التمايل
    public float bobAmount = 0.05f;       // مقدار التمايل

    private float targetAngle = 0f;
    private float currentAngle = 0f;
    private bool turningRight = true;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    void Update()
    {
        // حركة الكاميرا يمين ويسار تلقائيًا
        if (turningRight)
        {
            targetAngle = rotationRange;
            if (currentAngle >= rotationRange - 1f)
                turningRight = false;
        }
        else
        {
            targetAngle = -rotationRange;
            if (currentAngle <= -rotationRange + 1f)
                turningRight = true;
        }

        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * smoothness);
        transform.localRotation = Quaternion.Euler(0, currentAngle, 0);

        // تمايل خفيف (يشبه تنفس الشخصية أو الكاميرا المحمولة)
        float bobOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.localPosition = originalPosition + new Vector3(0, bobOffset, 0);
    }
}
