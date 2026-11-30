using UnityEngine;

public class WeaponEquip : MonoBehaviour
{
    // Drag your weapon GameObject here in the Unity Inspector
    public GameObject weapon; 

    void Start()
    {
        // Hide the weapon when the game starts
        weapon.SetActive(false); 
    }

    void Update()
    {
        // Check if the "1" key was pressed down on this frame
        if (Input.GetKeyDown(KeyCode.W))
        {
            // Make the weapon appear
            weapon.SetActive(true);
        }
    }
}