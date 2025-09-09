using UnityEngine;
using UnityEngine.AI;

public class Passanger : MonoBehaviour
{
    private Transform target;
    private float speed = 3f;
    private bool isRunning = false;
    private float rotationSpeed = 10f;
    

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void RunTo(Transform targetPoint)
    {
        target = targetPoint;
        isRunning = true;
        if (animator != null)
            animator.SetBool("isRunning", true);
    }

    void Update()
    {
        if (isRunning && target != null)
        {
            // yön dön
            Vector3 direction = (target.position - transform.position).normalized;
            direction.y = 0;
            if (direction.magnitude > 0.01f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
            }

            // ilerle
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // hedefe ulaştı mı
            if (Vector3.Distance(transform.position, target.position) < 0.2f)
            {
                isRunning = false;
                if (animator != null)
                    animator.SetBool("isRunning", false);

                LevelManager.Instance.PassengerArrived();
                Destroy(gameObject);
            }
        }
    }
}
