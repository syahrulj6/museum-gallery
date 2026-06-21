using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    public Transform[] points;
    public float speed = 2f;
    public float reachDistance = 0.5f;
    public float rotationSpeed = 5f;

    private int currentPoint = 0;
    private bool movingForward = true;

    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetBool("IsMoving", true);
        }
    }

    private void Update()
    {
        if (points == null || points.Length == 0)
            return;

        Transform target = points[currentPoint];

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude > reachDistance)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime);

            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                speed * Time.deltaTime);
        }
        else
        {
            MoveToNextPoint();
        }
    }

    private void MoveToNextPoint()
    {
        if (movingForward)
        {
            currentPoint++;

            // Sampai waypoint terakhir
            if (currentPoint >= points.Length)
            {
                currentPoint = points.Length - 2;
                movingForward = false;
            }
        }
        else
        {
            currentPoint--;

            // Sampai waypoint pertama
            if (currentPoint < 0)
            {
                currentPoint = 1;
                movingForward = true;
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (points == null || points.Length == 0)
            return;

        Gizmos.color = Color.yellow;

        foreach (Transform point in points)
        {
            if (point != null)
                Gizmos.DrawSphere(point.position, 0.2f);
        }

        for (int i = 0; i < points.Length - 1; i++)
        {
            if (points[i] != null && points[i + 1] != null)
            {
                Gizmos.DrawLine(
                    points[i].position,
                    points[i + 1].position);
            }
        }
    }
}