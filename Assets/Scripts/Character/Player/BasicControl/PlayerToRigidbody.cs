using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerToRigidbody : MonoBehaviour
{
    public GameObject player;
    public float speed = 5f;

    void Update()
    {
        PlayerMove_KeyToRigidbody1();
        //PlayerMove_KeyToRigidbody2();
    }

    public void PlayerMove_KeyToRigidbody1()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        if (Input.GetKey(KeyCode.W) | Input.GetKey(KeyCode.S))
        {
            player.GetComponent<Rigidbody>().linearVelocity = Vector3.forward * moveVertical * speed;
        }
        if (Input.GetKey(KeyCode.A) | Input.GetKey(KeyCode.D))
        {
            player.GetComponent<Rigidbody>().linearVelocity = Vector3.right * moveHorizontal * speed;
        }
    }

    public void PlayerMove_KeyToRigidbody2()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        player.GetComponent<Rigidbody>().AddForce(Vector3.forward * moveVertical * speed);
        player.GetComponent<Rigidbody>().AddForce(Vector3.right * moveHorizontal * speed);
    }
}
