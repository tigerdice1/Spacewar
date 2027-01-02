using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour{
    private static SceneLoader _instance;

    public static SceneLoader Instance(){
        return _instance;
    }

    public void LoadLocalScene(string sceneName){
        SceneManager.LoadScene(sceneName);
    }
    void Awake(){
        if(_instance == null){  
            _instance = this;
        }
    }
}