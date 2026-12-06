using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)] public float parallaxX = 0.5f;
    [Range(0f, 1f)] public float parallaxY = 0.5f;
    public bool infiniteX;

    Transform cam;
    Vector3 lastCamPos;
    float tileWidth;

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;
        tileWidth = GetComponent<SpriteRenderer>().sprite.bounds.size.x * transform.lossyScale.x;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - lastCamPos;
        transform.position += new Vector3(delta.x * parallaxX, delta.y * parallaxY, 0f);
        lastCamPos = cam.position;

        if (infiniteX)
        {
            float offset = cam.position.x - transform.position.x;
            if (Mathf.Abs(offset) >= tileWidth)
                transform.position += new Vector3(Mathf.Sign(offset) * tileWidth, 0f, 0f);
        }
    }
}
