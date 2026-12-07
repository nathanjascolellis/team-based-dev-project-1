using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using  UnityEngine.SceneManagement;

public class HealthBar : MonoBehaviour
{
    // Start is called before the first frame update

    //IN CLASS
    public Slider slider;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetHealth(int health)
    {
        slider.value = health;
        //// Debug.Log("sethealth called"); 
    }
}

// public void SetMinHealth(int health)
// {
//     Slider.minValue = health;
//     {
//         SceneManager.LoadScene("EndScene");
//     }   
// }  