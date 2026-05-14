using UnityEngine;

public class checkandprint : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        var entering = other.gameObject;
        Debug.Log("Trigger entered with " + entering.name);

        var pc = entering.GetComponent<PlayerCollision>();
        if (pc != null)
        {
            int count = pc.CollectibleCount;
            if (count >= 5)
            {
                Debug.Log("collCount >= 5 - destroying door: " + gameObject.name);
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Need 5 collectibles to open door. Current: " + count);
            }
        }
    }
}
