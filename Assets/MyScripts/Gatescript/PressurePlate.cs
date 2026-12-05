
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public Transform door;
    public float doorOpenHeight = 5f;
    public float doorSpeed = 2f;

    private bool doorOpen = false;
    private Vector3 doorClosedPosition;
    private Vector3 doorOpenPosition;

    void start()
    {
        if(Door != null)
        {
            doorClosedPosition = door.position;
            doorOpenPosition = doorClosedPosition + Vector3.up * doorOpenHeight;
        }
    }
    void Update()
    {
        if (door != null & doorOpen)
        {
            door.position = Vector3.Lerp(door.position,doorOpenPosition,doorSpeed * Time.deltaTime);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Crate"))
        {
            doorOpen = true;
            Debug.Log("Pressure Plate Activated!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Crate"))
        {
            Debug.Log("Pressure Plate Deactivated!");
        }
    }
}
