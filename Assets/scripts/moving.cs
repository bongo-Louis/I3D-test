using UnityEngine;

public class moving : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float rotationSpeed = 90f;
    private Vector3 randomDirection;
    private Vector3 randomRotation;
    private float timer = 0f;
    private float changeInterval = 2f;
    private float boundarySize = 30f;
    private Vector3 boundsCenter = Vector3.zero;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= changeInterval)
        {
            randomDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            randomRotation = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            timer = 0f;
        }
        
        transform.position += randomDirection * moveSpeed * Time.deltaTime;
        transform.Rotate(randomRotation * rotationSpeed * Time.deltaTime);
        
        // Confine to 30x30x30 space centered at origin
        float half = boundarySize / 2f;
        Vector3 clampedPos = transform.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, -half, half);
        clampedPos.y = Mathf.Clamp(clampedPos.y, -half, half);
        clampedPos.z = Mathf.Clamp(clampedPos.z, -half, half);
        transform.position = clampedPos;
    }
}
