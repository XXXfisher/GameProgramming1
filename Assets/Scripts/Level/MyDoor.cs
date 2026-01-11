using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MyDoor : MonoBehaviour
{
    public Transform teleportTarget;
    public Transform player;

    public float newSize;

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
        var cc = player.GetComponent<CharacterController>(); 
        var tpc = player.GetComponent<ThirdPersonController>(); 
        if (tpc != null) tpc.enabled = false; 
        if (cc != null) cc.enabled = false;
        player.localScale = new Vector3(newSize, newSize, newSize);

        player.transform.SetPositionAndRotation(teleportTarget.position, teleportTarget.rotation); 

        if (cc != null) cc.enabled = true; 
        if (tpc != null) tpc.enabled = true;
        Invoke("EnableMovement", 0.1f);
        
    }

    private void EnableMovement()
    {
        
        player.localScale = new Vector3(newSize, newSize, newSize);

        Debug.Log("Teleport success");
    }
}
