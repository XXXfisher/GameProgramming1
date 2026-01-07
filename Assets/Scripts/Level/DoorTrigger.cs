using UnityEngine;
using UnityEngine.InputSystem;

public class DoorTrigger : MonoBehaviour
{
    public GameObject teleportHint;

    public MyDoor myDoor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        teleportHint.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            teleportHint.gameObject.SetActive(true);

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Debug.Log("E key pressed - teleporting");
                myDoor.Teleport();
                teleportHint.gameObject.SetActive(false);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            teleportHint.gameObject.SetActive(false);
        }
    }


}
