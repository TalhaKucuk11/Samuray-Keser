using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 8f;
    public float offsetX = 2f;

    private float fixedY;
    private Rigidbody2D targetRb;

    void Start()
    {
        fixedY = transform.position.y;
        // Player'ın Rigidbody2D'sini al
        if (target != null)
            targetRb = target.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x + offsetX;
        float newX = Mathf.Lerp(transform.position.x, targetX, smoothSpeed * Time.fixedDeltaTime);

        transform.position = new Vector3(newX, fixedY, transform.position.z);
    }
}