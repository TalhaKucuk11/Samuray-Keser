using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("Parallax Hızı")]
    [Range(0f, 1f)]
    public float parallaxFactor = 0.5f;

    private Transform cam;
    private float startCamX;
    private float startObjX;
    private float spriteWidth;

    void Start()
    {
        cam = Camera.main.transform;
        startCamX = cam.position.x;
        startObjX = transform.position.x;
        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate()
    {
        // Kamera ne kadar hareket etti
        float camDelta = cam.position.x - startCamX;

        // Objeyi parallax hızında taşı
        float newX = startObjX + (camDelta * parallaxFactor);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // Sonsuz döngü — sprite bittiyinde yeniden konumlan
        if (camDelta > startObjX + spriteWidth)
            startObjX += spriteWidth;
        else if (camDelta < startObjX - spriteWidth)
            startObjX -= spriteWidth;
    }
}