using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroPlayerMotion : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 0.5f;       // سرعة الحركة للأمام والخلف
    public float walkDistance = 1.5f;    // المسافة التي يتحركها اللاعب ذهاباً وإياباً

    [Header("Rotation Settings")]
    public float rotationSpeed = 10f;    // سرعة الدوران
    public float rotationRange = 25f;    // أقصى زاوية يمين ويسار
    public float smoothness = 2f;        // سلاسة الدوران

    [Header("Camera Settings")]
    public Transform cameraTransform;
    public float bobSpeed = 1f;          // سرعة التمايل
    public float bobAmount = 0.05f;      // مقدار التمايل
    public string nextSceneName = "SampleScene"; // اسم المشهد التالي

    private Vector3 startPosition;
    private bool movingForward = true;
    private bool turningRight = true;
    private float currentAngle = 0f;
    private Vector3 cameraStartPos;
    private bool canStart = false;

    void Start()
    {
        startPosition = transform.position;
        cameraStartPos = cameraTransform.localPosition;
    }

    void Update()
    {
        if (!canStart)
        {
            HandleMovement();
            HandleRotation();
            HandleCameraBob();

            if (Input.GetKeyDown(KeyCode.Return))
            {
                canStart = true;
                StartGame();
            }
        }
    }

    void HandleMovement()
    {
        // حركة اللاعب للأمام والخلف
        if (movingForward)
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            if (Vector3.Distance(startPosition, transform.position) >= walkDistance)
                movingForward = false;
        }
        else
        {
            transform.position -= transform.forward * moveSpeed * Time.deltaTime;
            if (Vector3.Distance(startPosition, transform.position) <= 0.1f)
                movingForward = true;
        }
    }

    void HandleRotation()
    {
        // دوران يمين ويسار بسلاسة
        if (turningRight)
        {
            currentAngle = Mathf.Lerp(currentAngle, rotationRange, Time.deltaTime * smoothness);
            if (Mathf.Abs(currentAngle - rotationRange) < 0.5f)
                turningRight = false;
        }
        else
        {
            currentAngle = Mathf.Lerp(currentAngle, -rotationRange, Time.deltaTime * smoothness);
            if (Mathf.Abs(currentAngle + rotationRange) < 0.5f)
                turningRight = true;
        }

        // دوران اللاعب بالكامل (وليس الكاميرا فقط)
        transform.localRotation = Quaternion.Euler(0, currentAngle, 0);
    }

    void HandleCameraBob()
    {
        // تمايل خفيف بالكاميرا
        float bobOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        cameraTransform.localPosition = cameraStartPos + new Vector3(0, bobOffset, 0);
    }

    void StartGame()
    {
        // توقف الحركة والانتقال للمشهد التالي
        SceneManager.LoadScene(nextSceneName);
    }
}
