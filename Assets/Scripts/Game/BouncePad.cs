using UnityEngine;

/// <summary>
/// Launches any Rigidbody (such as the player orb) upward on contact.
/// </summary>
public class BouncePad : MonoBehaviour
{
    [SerializeField] private float bounceVelocity = 14f;
    [SerializeField] private float cooldown = 0.25f;

    private float nextAllowedTime;

    private void OnCollisionEnter(Collision collision)
    {
        TryBounce(collision.rigidbody);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryBounce(other.attachedRigidbody);
    }

    private void TryBounce(Rigidbody targetRb)
    {
        if (targetRb == null || targetRb.isKinematic || Time.time < nextAllowedTime)
        {
            return;
        }

        Vector3 velocity = targetRb.linearVelocity;
        if (velocity.y < 0f)
        {
            velocity.y = 0f;
            targetRb.linearVelocity = velocity;
        }

        targetRb.AddForce(Vector3.up * bounceVelocity, ForceMode.VelocityChange);
        nextAllowedTime = Time.time + cooldown;
    }
}
