using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CloudScroller : MonoBehaviour
{
    [Header("Movement")]
    public float minSpeed = 1.0f;
    public float maxSpeed = 2.5f;

    [Header("Vertical Spawn")]
    public bool randomYLevel = true;
    public float verticalPadding = 0.5f;

    private SpriteRenderer _renderer;
    private Camera _cam;
    private float _currentSpeed;
    //private float _startY;
 

    void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _cam = Camera.main;
        // _startY = transform.position.y;
    }

    void Start()
    {
        SpawnInsideView();
    }

    void Update()
    {
        if (_cam == null) return;

        transform.position += Vector3.left * (_currentSpeed * Time.deltaTime);

        GetCameraWorldBounds(out float minX, out float maxX, out float minY, out float maxY);

        // Wait until the rightmost edge of the cloud is completely past the left edge of the camera
        if (_renderer.bounds.max.x < minX)
        {
            float halfWidth = _renderer.bounds.extents.x;
            float halfHeight = _renderer.bounds.extents.y;

            float spawnX = maxX + halfWidth;
            float spawnY = transform.position.y;

            if (randomYLevel)
            {
                float minSpawnY = minY + halfHeight + verticalPadding;
                float maxSpawnY = maxY - halfHeight - verticalPadding;

                spawnY = minSpawnY <= maxSpawnY
                    ? Random.Range(minSpawnY, maxSpawnY)
                    : Random.Range(minY, maxY);
            }

            transform.position = new Vector3(spawnX, spawnY, transform.position.z);
            _currentSpeed = Random.Range(minSpeed, maxSpeed);
        }
    }

    private void SpawnInsideView()
    {
        if (_cam == null) return;

        GetCameraWorldBounds(out float minX, out float maxX, out float minY, out float maxY);
        float halfWidth = _renderer.bounds.extents.x;
        float halfHeight = _renderer.bounds.extents.y;

        float minXSpawn = minX + halfWidth;
        float maxXSpawn = maxX - halfWidth;

        float x = minXSpawn <= maxXSpawn ? Random.Range(minXSpawn, maxXSpawn) : _cam.transform.position.x;
        float y = transform.position.y;

        if (randomYLevel)
        {
            float minYSpawn = minY + halfHeight + verticalPadding;
            float maxYSpawn = maxY - halfHeight - verticalPadding;
            y = minYSpawn <= maxYSpawn ? Random.Range(minYSpawn, maxYSpawn) : _cam.transform.position.y;
        }

        transform.position = new Vector3(x, y, transform.position.z);
        _currentSpeed = Random.Range(minSpeed, maxSpeed);
    }

    private void GetCameraWorldBounds(out float minX, out float maxX, out float minY, out float maxY)
    {
        float zDist = Mathf.Abs(transform.position.z - _cam.transform.position.z);
        Vector3 bottomLeft = _cam.ViewportToWorldPoint(new Vector3(0f, 0f, zDist));
        Vector3 topRight = _cam.ViewportToWorldPoint(new Vector3(1f, 1f, zDist));

        minX = bottomLeft.x;
        maxX = topRight.x;
        minY = bottomLeft.y;
        maxY = topRight.y;
    }
}
