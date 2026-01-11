using UnityEngine;
using UnityEngine.InputSystem;

public class DoorTrigger : MonoBehaviour
{
    public GameObject teleportHint;
    public MyDoor myDoor;

    private bool playerInRange = false;

    void Start()
    {
        teleportHint.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E key pressed - teleporting");
            myDoor.Teleport();
            teleportHint.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            teleportHint.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            teleportHint.SetActive(false);
        }
    }
}
