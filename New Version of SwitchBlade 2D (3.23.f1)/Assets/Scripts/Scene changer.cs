using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scenechanger : MonoBehaviour
{
    // Start is called before the first frame update

    //CCNY MW IN CLASS

    //GLOBAL VARIBLES

    public int SceneNumber;
    //0 = StartScene
    //1  = MainScene
    //3 = EndScene
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("Title Screen");
            Debug.Log("Start scene Controls");
        }
        else if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Level 2 Loaded");

            SceneManager.LoadScene("Level 2");
      
        }
      if(SceneNumber == 0)
      {
        StartSceneControls(); 
      }
      else if (SceneNumber == 1) //in main scene
        {
            SampleSceneControls();
        }
        else if(SceneNumber == 2)
        {
            EndSceneControls();
        }
      else if (SceneNumber == 3)
      {
          StartSceneControls();
      }
       
    }
    public void StartSceneControls()
    {
      if(Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("Title Screen");
            Debug.Log("Title Loaded");
        }   
      else if (Input.GetKeyDown(KeyCode.P))
      {
          Debug.Log("Level 2 Loaded");

          SceneManager.LoadScene("Level 2");
      
      }
      else if (Input.GetKeyDown(KeyCode.O))
      {
          Debug.Log("Level 3 Loaded");

          SceneManager.LoadScene("Level 3");
      
      }
    }    

    public void SampleSceneControls()
    {
        // if (Input.GetKeyDown(KeyCode.R))
        // {
        //     SceneManager.LoadScene("StartScene");
        //    s Debug.Log("Start scene Controls");
        // }
//        Debug.Log("Main Scene Controls");
    }

    public void EndSceneControls()
    {
        
        Debug.Log("end scene Controls");
    }

    public void MoveToScene()
    {
        SceneManager.LoadScene("N/A");
    }

    public void MoveToScene(int sceneID)
    {
        SceneManager.LoadScene("Level 1");
    }

    // public void MoveToScene2(int sceneID)
    // {
    //     if (Input.GetKeyDown(KeyCode.P))
    //     {
    //         Debug.Log("Level 2 Loaded");
    //
    //         SceneManager.LoadScene("Level 2");
    //     }
    // }

    public void MoveToScene3()
    {
        SceneManager.LoadScene("Level 3");
    }
}

