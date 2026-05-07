using UnityEngine;

public class checkandprint : MonoBehaviour
{
    private int points = 0;

    void Start()
    {
    }

    void Update()
    {
    }

    void OnTriggerEnter(Collider collision)
    {
        var door = collision.gameObject;
        Debug.Log("Trigger entered with " + door.name);
        
        if (points == 5)
        {
            Debug.Log("Points is 5 - destroying door");
            Destroy(door);
        }
    }
}
