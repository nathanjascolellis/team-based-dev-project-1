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
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("Title Screen");
            Debug.Log("Start scene Controls");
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
          int sceneID = 0;
          MoveToScene(sceneID: int playerID: sceneID);
      }
       
    }
    public void StartSceneControls()
    {
      if(Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("Title Screen");
        }   
    }    

    public void SampleSceneControls()
    {
        // if (Input.GetKeyDown(KeyCode.R))
        // {
        //     SceneManager.LoadScene("StartScene");
        //     Debug.Log("Start scene Controls");
        // }
        Debug.Log("Main Scene Controls");
    }

    public void EndSceneControls()
    {
        
        Debug.Log("end scene Controls");
    }

    public void MoveToScene()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void MoveToScene(int sceneID)
    {
        SceneManager.LoadScene("Level 1");
    }

    public void MoveToScene(int sceneID, int playerID)
    {
        SceneManager.LoadScene("Level 2");
    }

    public void MoveToScene(int sceneID, int playerID, int e)
    {
        SceneManager.LoadScene("Level 3");
    }
}

