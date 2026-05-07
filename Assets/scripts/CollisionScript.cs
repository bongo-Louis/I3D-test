using UnityEngine;

public class CollisionScript : MonoBehaviour
{
    private int points = 0;

    void OnCollisionEnter(Collision collision)
    {
        var other = collision.gameObject;
        print("Collision Detected with " + other.name);

        if (other.CompareTag("Player") || other.name.ToLower().Contains("player"))
        {
            Destroy(gameObject);
            return;
        }

        Destroy(other);
        points++;
        print("Points: " + points);
    }

    void OnCollisionExit(Collision collision)
    {
        print("Collision Ended with" + collision.gameObject.name);
    }
}
