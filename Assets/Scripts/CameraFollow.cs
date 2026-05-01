using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Tooltip("Personaje al que sigue la cámara.")]
    public Transform target;

    [Tooltip("Desplazamiento respecto al personaje en X y Y.")]
    public Vector2 offsetXY = new Vector2(0f, 3f);

    [Tooltip("Suavizado de seguimiento (mayor = más suave).")]
    public float smoothTime = 0.15f;

    float fixedZ;
    Vector3 velocity;

    void Start()
    {
        fixedZ = transform.position.z;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(
            target.position.x + offsetXY.x,
            target.position.y + offsetXY.y,
            fixedZ
        );

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
