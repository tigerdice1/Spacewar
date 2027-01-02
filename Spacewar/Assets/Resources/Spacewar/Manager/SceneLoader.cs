using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 이름으로 로컬 씬을 여는 보조 컴포넌트이다. 현재 메인메뉴 Start는 이 클래스를 거치지 않는다.
public class SceneLoader : MonoBehaviour{
    private static SceneLoader _instance;

    // 씬에 등록된 대표 로더를 반환한다.
    public static SceneLoader Instance(){
        return _instance;
    }

    // Build Settings에 등록된 씬 이름을 받아 동기 방식으로 전환한다.
    public void LoadLocalScene(string sceneName){
        SceneManager.LoadScene(sceneName);
    }
    // 대표 로더가 없으면 자신을 등록한다.
    void Awake(){
        if(_instance == null){  
            _instance = this;
        }
    }
}