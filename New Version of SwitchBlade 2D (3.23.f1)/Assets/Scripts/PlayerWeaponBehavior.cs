using UnityEngine;

public class PlayerWeaponBehavior : MonoBehaviour
{
    // variables used and modified in this script
    bool isAttacking = false;
    string currentBlade;
    float attackSpeed;
    float resetSpeed;

    // tweakable variables
    public float woodAttackSpeed;
    public float woodResetSpeed;
    public float pizzaAttackSpeed;
    public float pizzaResetSpeed;
    public float gunAttackSpeed;
    public float gunResetSpeed;
    public float daggerAttackSpeed;
    public float daggerResetSpeed;

    // references to other objects in the scene
    public GameObject player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // include code to attack or switch blades here
    }

    // Attack is called once when the attack button is pressed
    void Attack()
    {
        // activate attacking animation based on current blade

        // activate reset animation based on current blade
    }

    // NextBlade is called once when the blade switch button is pressed
    void NextBlade()
    {
        // check blade list to find which one comes after the current one

        // update all blade properties to those listed under the next blade in the list
    }
}
