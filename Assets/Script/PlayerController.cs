/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Animator anim;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 150f;      // سرعة الدوران عند استخدام الأسهم (يستخدم في TPS)
    public float mouseSensitivity = 5f;     // (غير مستخدم في FPS - دور الكاميرا)
    public float jumpForce = 5f;

    [Header("View Mode (controlled by CameraFollow)")]
    public bool isFirstPerson = false;      // يتم تعيينها من CameraFollow عبر SetFirstPerson()

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform muzzle;
    public float fireRate = 0.5f;
    private float nextFire = 0f;

    public AudioSource audioSource;   // لتشغيل الصوت
    public AudioClip gunShotSound;    // ملف صوت إطلاق النار


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        if (rb == null)
            Debug.LogWarning("⚠️ لا توجد Rigidbody على اللاعب!");
        if (anim == null)
            Debug.LogWarning("⚠️ لا توجد Animator على اللاعب (اختياري).");
        if (muzzle == null)
            Debug.LogWarning("⚠️ مُعين Muzzle غير موجود. ضع Transform لفوهة السلاح.");
    }

    void Update()
    {
        if (rb == null) return;

        HandleMovement();
        HandleRotation(); // يعتمد على isFirstPerson
        HandleShooting();
        HandleOtherInputs();
    }

    void HandleMovement()
    {
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            if (anim) anim.SetBool("run", true);
            Vector3 newPos = transform.position + transform.forward * moveSpeed * Time.deltaTime;
            rb.MovePosition(newPos);
        }
        else
        {
            if (anim) anim.SetBool("run", false);
        }
    }

    void HandleRotation()
    {
        
        // عندما يكون في منظور الشخص الأول، لا نجري أي دوران هنا.
        // دوران اللاعب في FPS يتم بواسطة CameraFollow (لتجنّب التعارض).
        if (isFirstPerson)
        {
            return;
        }

        // في منظور الشخص الثالث: مفاتيح الأسهم والماوس تعمل هنا
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            transform.Rotate(Vector3.up * -rotationSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            transform.Rotate(Vector3.up * mouseX * mouseSensitivity);
        }
    }

    void HandleShooting()
    {
        if (Input.GetMouseButtonDown(1) && Time.time > nextFire)
        {
            FireBullet();
            nextFire = Time.time + fireRate;
        }
    }

    void HandleOtherInputs()
    {
        if (Input.GetKeyUp(KeyCode.Mouse1))
        {
            if (anim) anim.SetTrigger("attack");

             // 🎯 تشغيل صوت إطلاق النار
            if (audioSource && gunShotSound)
            audioSource.PlayOneShot(gunShotSound);
        }
    }

    void FireBullet()
    {
        if (bulletPrefab == null || muzzle == null)
        {
            Debug.LogWarning("⚠️ Bullet prefab أو muzzle غير معين في PlayerController.");
            return;
        }

        GameObject bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Vector3 shootDirection = muzzle.forward;
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null) bulletRb.velocity = shootDirection * 50f;
        Destroy(bullet, 3f);
    }

    // هذه الدالة تستدعى من CameraFollow لإعلام اللاعب بوضع المنظور
    public void SetFirstPerson(bool val)
    {
        isFirstPerson = val;
    }
}
