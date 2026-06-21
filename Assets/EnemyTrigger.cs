using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        LogIfPlayer(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        LogIfPlayer(collision.gameObject);
    }

    private void LogIfPlayer(GameObject otherObject)
    {
        if (otherObject.CompareTag("Player") || otherObject.transform.root.CompareTag("Player"))
        {
            Debug.Log("Ati ati cak!");
        }
    }
}