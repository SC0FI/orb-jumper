using UnityEngine;

/// <summary>
/// Respawns the player orb at the last checkpoint (or start position) when falling below fallThresholdY.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class FallRespawn : MonoBehaviour
{
    [SerializeField] private float fallThresholdY = -6f;
    [SerializeField] private Vector3 respawnPosition;
    [SerializeField] private bool useInitialPositionOnStart = true;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (useInitialPositionOnStart)
        {
            respawnPosition = transform.position;
        }
    }

    private void FixedUpdate()
    {
        if (transform.position.y < fallThresholdY)
        {
            Respawn();
        }
    }

    public void SetCheckpoint(Vector3 newRespawnPosition)
    {
        respawnPosition = newRespawnPosition;
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = respawnPosition;
    }
}
