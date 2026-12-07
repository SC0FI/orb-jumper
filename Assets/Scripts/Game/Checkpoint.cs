using UnityEngine;

/// <summary>
/// Updates the player's FallRespawn checkpoint when the player touches this platform.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Vector3 respawnOffset = new Vector3(0f, 1.5f, 0f);

    private void OnCollisionEnter(Collision collision)
    {
        UpdateCheckpoint(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        UpdateCheckpoint(other.gameObject);
    }

    private void UpdateCheckpoint(GameObject other)
    {
        if (other.TryGetComponent(out FallRespawn respawn))
        {
            respawn.SetCheckpoint(transform.position + respawnOffset);
        }
    }
}
