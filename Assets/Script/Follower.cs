/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using UnityEngine.AI;

public class Follower : MonoBehaviour
{
    public Transform player;          // اللاعب
    public float followDistance = 2f; // المسافة المطلوبة من اللاعب
    public float speed = 5f;          // سرعة الذئب

    private NavMeshAgent agent;
    private Animator anim;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
        }

        agent.speed = speed;
        agent.stoppingDistance = followDistance; // هنا يتم ضبط المسافة التي يتوقف عندها الذئب

        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > followDistance)
        {
            // الذئب يتحرك نحو اللاعب
            agent.SetDestination(player.position);
            if (anim)
            {
                anim.SetBool("Run", true);
                anim.SetBool("Idle", false);
            }
        }
        else
        {
            // الذئب توقف
            agent.ResetPath();
            if (anim)
            {
                anim.SetBool("Run", false);
                anim.SetBool("Idle", true);
            }
        }

        // مثال للهجوم عند الضغط على Space
        if (Input.GetKeyUp(KeyCode.Space) && distance <= followDistance + 0.5f)
        {
            if (anim) anim.SetTrigger("attack");
        }
    }
}
