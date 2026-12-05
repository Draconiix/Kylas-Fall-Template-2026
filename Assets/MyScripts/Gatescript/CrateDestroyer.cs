using UnityEngine;

public class CrateDestroyer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Crate"))
        {
            Destroy(other.gameObject);
        }
    }
}
