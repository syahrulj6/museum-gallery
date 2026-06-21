using UnityEngine;

public class CollectItem : MonoBehaviour
{
    public string playerTag = "Player";
    public int coinValue = 1;

    [Header("Audio")]
    public AudioClip collectSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            CoinManager.Instance.AddCoin(coinValue);

            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    collectSound,
                    transform.position
                );
            }

            Debug.Log("Coin diambil!");
            Destroy(gameObject);
        }
    }
}