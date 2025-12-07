using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombatInput : MonoBehaviour
{
    public ProceduralAttack attackScripts;


        void Update()
        {
            if (attackScripts == null)
            {
                Debug.LogWarning("Attack script reference is missing!");
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                attackScripts.StartAttack();
            }
            else if (Input.GetMouseButtonUp(0))
            {
                attackScripts.ReleaseAttack();
            }

        }
}  

