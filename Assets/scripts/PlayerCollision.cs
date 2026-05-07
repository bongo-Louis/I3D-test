using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private int points = 0;

    void Start()
    {
    }

    void Update()
    {
    }

    void OnCollisionEnter(Collision collision)
    {
        var other = collision.gameObject;
        Debug.Log("Player collided with " + other.name);

        if (other.CompareTag("Bolas") || other.name.ToLower().Contains("bola"))
        {
            Destroy(other);
            points++;
            Debug.Log("Points: " + points);
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        var door = collision.gameObject;
        Debug.Log("Player entered trigger: " + door.name);

        if (points == 5)
        {
            Debug.Log("Points = 5, destroying door");
            Destroy(door);
        }
    }
}
