using UnityEngine;

[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
public class EnemyAnimator : MonoBehaviour
{   
    [SerializeField] private float speedSmoothing = 10f;
    private Animator animator;
    private UnityEngine.AI.NavMeshAgent agent;
    private float currentSpeed;

    private void Awake()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        animator =GetComponentInChildren<Animator>();
    }

    private void Update()
    {

        if (animator == null)
        {
            return;
        }


        float targetSpeed = agent.velocity.magnitude;
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, speedSmoothing * Time.deltaTime);

        animator.SetFloat("Speed", currentSpeed);
        animator.SetFloat("MotionSpeed", 1f);
        animator.SetBool("Grounded", true);
    }
}
