using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Smoothly oscillates a platform between its start position and an offset,
/// carrying any Rigidbody resting on top of it.
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 moveOffset = new Vector3(0f, 0f, 3f);
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float startPhaseOffset = 0f;

    private Vector3 startPosition;
    private Vector3 lastPosition;
    private readonly HashSet<Rigidbody> riders = new HashSet<Rigidbody>();

    private void Start()
    {
        startPosition = transform.position;
        lastPosition = startPosition;
    }

    private void FixedUpdate()
    {
        float t = (Mathf.Sin((Time.time * speed) + startPhaseOffset) + 1f) * 0.5f;
        Vector3 targetPosition = startPosition + moveOffset * t;
        Vector3 delta = targetPosition - lastPosition;

        transform.position = targetPosition;
        lastPosition = targetPosition;

        if (delta.sqrMagnitude > 0f && riders.Count > 0)
        {
            foreach (Rigidbody rb in riders)
            {
                if (rb != null && !rb.isKinematic)
                {
                    rb.MovePosition(rb.position + delta);
                }
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null && !collision.rigidbody.isKinematic)
        {
            riders.Add(collision.rigidbody);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            riders.Remove(collision.rigidbody);
        }
    }
}
