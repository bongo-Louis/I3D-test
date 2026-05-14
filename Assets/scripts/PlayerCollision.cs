using UnityEngine;

public class PlayerCollision : MonoBehaviour


{
    GameObject currentCollectible;
    int collCount = 0;

    // Expose the collectible count for other scripts (read-only)
    public int CollectibleCount { get { return collCount; } }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Colle")
        {
            currentCollectible = collision.gameObject;
        }

    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject == currentCollectible)
        {
            currentCollectible = null;
        }
    }

    void OnInteract()
    {
        if (currentCollectible == null)
        {
            Debug.Log("No collectible in range to interact with.");
            return;
        }

        if (!currentCollectible.activeInHierarchy)
        {
            Debug.Log("Collectible is no longer available.");
            currentCollectible = null;
            return;
        }

        collCount++;
        Debug.Log("Player has collected " + collCount + " collectibles");
        Destroy(currentCollectible);
        currentCollectible = null;
    }
}
