/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public PlayerController playerController; // اضبط هذا في الـ Inspector أو اتركه null ليجده تلقائياً

    [Header("Third Person Settings")]
    public Vector3 thirdPersonOffset = new Vector3(0, 5, -7);
    public float thirdPersonSmoothSpeed = 0.125f;

    [Header("First Person Settings")]
    public Vector3 firstPersonOffset = new Vector3(0, 1.6f, 0);
    public float firstPersonSmoothSpeed = 0.05f;

    [Header("Mouse Control (FPS)")]
    public float mouseSensitivity = 2f;
    public float pitchLimit = 80f;

    [Header("General")]
    public float rotationSmoothTime = 0.1f;
    public KeyCode switchViewKey = KeyCode.C;

    private bool isFirstPerson = false;
    private Vector3 currentVelocity;

    private float yaw = 0f;
    private float pitch = 0f;
    private Vector2 smoothInput;
    private Vector2 currentVelocityMouse;

    void Start()
    {
        if (player == null)
        {
            Debug.LogWarning("⚠️ CameraFollow: ضع مرجع اللاعب (Transform).");
            enabled = false;
            return;
        }

        if (playerController == null)
        {
            playerController = player.GetComponent<PlayerController>();
            if (playerController == null)
                Debug.LogWarning("⚠️ CameraFollow: لم يتم العثور على PlayerController على اللاعب. اضبط المرجع يدوياً إذا لزم الأمر.");
        }
    }

    void LateUpdate()
    {
        if (!player) return;

        if (Input.GetKeyDown(switchViewKey))
            SwitchView();

        if (isFirstPerson)
            HandleFirstPerson();
        else
            HandleThirdPerson();
    }

    private void HandleFirstPerson()
    {
        transform.parent = player;

        // الموضع النسبي (بـ Lerp للنعومة)
        transform.localPosition = Vector3.Lerp(transform.localPosition, firstPersonOffset, firstPersonSmoothSpeed);

        // التحكم بالماوس فقط عند الضغط على الزر الأيسر
        if (Input.GetMouseButton(0))
        {
            Vector2 mouseInput = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * mouseSensitivity;
            smoothInput = Vector2.SmoothDamp(smoothInput, mouseInput, ref currentVelocityMouse, rotationSmoothTime);

            yaw += smoothInput.x;
            pitch -= smoothInput.y;
            pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

            // تطبيق الدوران: Yaw على اللاعب، Pitch على الكاميرا
            player.rotation = Quaternion.Euler(0, yaw, 0);
            transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        }
        else
        {
            // حافظ على نفس الـpitch (لا نغيّر yaw إذا لم تضغط — لأن اللاعب قد يدور عند الضغط)
            transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        }
    }

    private void HandleThirdPerson()
    {
        transform.parent = null;

        Vector3 desiredPosition = player.position + player.rotation * thirdPersonOffset;
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, thirdPersonSmoothSpeed);
        transform.position = smoothedPosition;

        Vector3 lookTarget = player.position + Vector3.up * 1.5f;
        Vector3 direction = lookTarget - transform.position;
        direction.y = 0;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothTime);
    }

    private void SwitchView()
    {
        isFirstPerson = !isFirstPerson;

        // أعلم PlayerController بحالة المنظور
        if (playerController != null)
            playerController.SetFirstPerson(isFirstPerson);

        if (isFirstPerson)
        {
            // ضبط زوايا البداية
            yaw = player.eulerAngles.y;
            pitch = 0f;

            transform.parent = player;
            transform.localPosition = firstPersonOffset;
            transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        }
        else
        {
            transform.parent = null;
            transform.position = player.position + player.rotation * thirdPersonOffset;
            transform.rotation = Quaternion.LookRotation(player.position + Vector3.up * 1.5f - transform.position);
            currentVelocity = Vector3.zero;
        }
    }
}
