using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MyDoor : MonoBehaviour
{
    public Transform teleportTarget;
    public GameObject player;

    public float newSize;

    public const float TELEPORT_DURATION = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // teleportation logic : press E to teleport to the objective door position
    public void Teleport()
    {
        if (player == null || teleportTarget == null)
        {
            Debug.LogWarning("Teleport failed: player or teleportTarget not assigned");
            return; 
        }

        // Disable CharacterController and ThirdPersonController before teleporting
        // player.GetComponent<CharacterController>().enabled = false; 
        // player.GetComponent<ThirdPersonController>().enabled = false; 
        //
        //
        // player.transform.SetPositionAndRotation(teleportTarget.position, teleportTarget.rotation);

        player.transform.position = teleportTarget.position;
        Invoke("EnableMovement",TELEPORT_DURATION );
        
    }

    private void EnableMovement()
    {
        
        player.transform.localScale = new Vector3(newSize, newSize, newSize);
        // player.GetComponent<CharacterController>().enabled = true; 
        // player.GetComponent<ThirdPersonController>().enabled = true; 
        Debug.Log("Teleport success");
    }
}
