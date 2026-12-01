using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    private float length, startpos;
    public GameObject cam;
    public float parallaxEffect = 0f;
    public float autoScrollSpeed = 0.5f;

    private float scrollOffset;

    void Start()
    {
        if (cam == null && Camera.main != null)
        {
            cam = Camera.main.gameObject;
        }

        startpos = transform.position.x;
        length = GetComponent<MeshRenderer>().bounds.size.x;
    }

    void Update()
    {
        if (cam == null) return;

        scrollOffset += autoScrollSpeed * Time.deltaTime;

        float temp = (cam.transform.position.x * (1f - parallaxEffect));
        float dist = (cam.transform.position.x * parallaxEffect) + scrollOffset;

        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        if (temp > startpos + length) startpos += length;
        else if (temp < startpos - length) startpos -= length;
    }
}
