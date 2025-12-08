using UnityEngine;
using Level;

public class Teleport : MonoBehaviour
{
    public RoomSpawnHandler targetRoomHandler;


    public bool teleportToCenter = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (targetRoomHandler == null)
        {
            return;
        }

        Vector3 targetPos;
        if (teleportToCenter)
            targetPos = targetRoomHandler.transform.position;
        else
        {
            var data = targetRoomHandler.roomSpawnData;
            if (data == null)
            {
                Debug.LogWarning("Teleport: targetRoomHandler.roomSpawnData 为空，退回到房间中心。");
                targetPos = targetRoomHandler.transform.position;
            }
            else
            {
                targetPos = targetRoomHandler.transform.TransformPoint(data.playerSpawn);
            }
        }

        var characterController = other.GetComponent<CharacterController>();
        var rb = other.GetComponent<Rigidbody>();

        if (characterController != null)
        {
            characterController.enabled = false;
            other.transform.position = targetPos;
            characterController.enabled = true;
        }
        else
        {
            other.transform.position = targetPos;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
    // Start is called once be
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
