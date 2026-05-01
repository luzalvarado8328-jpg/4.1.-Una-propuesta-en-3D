using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Vector3 spawnPoint = new Vector3(0f, 1.5f, 0f);
    public float fallY = -10f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (transform.position.y < fallY) Respawn();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Hazard")) Respawn();
    }

    void Respawn()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        transform.position = spawnPoint;
    }
}
