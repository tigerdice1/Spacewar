using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 같은 오브젝트의 Electricity를 읽어 자식 Light들의 켜짐 상태와 색을 제어한다.
public class LightController : MonoBehaviour
{
    [SerializeField]
    [Tooltip("조명 오브젝트들을 담아두는 함수입니다. 자동으로 자식오브젝트들이 할당됩니다.")]
    private List<Light> _lights;
    private Electricity _lightElectricity;

    /* Properties */
    // 캐시된 모든 조명의 색을 전달받은 색으로 바꾼다.
    public void SetLightColor(Color color){
        for(int i = 0; i < _lights.Count; i++){
            _lights[i].color = color;
        }
    }

    // HTML 색상 문자열이 유효하면 모든 조명에 같은 색을 적용한다.
    public void SetLightColorByHexCode(string hexCode){
        Color color;
        if (ColorUtility.TryParseHtmlString(hexCode, out color)){
            for(int i = 0; i < _lights.Count; i++){
            _lights[i].color = color;
            }
        }
    }
    
    // 디버그 모드에서 조명 목록과 전력 참조의 누락 여부를 로그로 확인한다.
    private void OnDebugMode(){
        if(_lights == null) Debug.Log("_lights is not Loaded. Location : " + gameObject);
        if(!_lightElectricity) Debug.Log("_lightElectricity is not Loaded. Location : " + gameObject);

    }
    

    // 자식 Light 목록과 자신의 Electricity 컴포넌트를 캐시한다.
    private void Initialize(){
        _lights = new List<Light>(this.GetComponentsInChildren<Light>());
        _lightElectricity = this.GetComponent<Electricity>();
    }
    // 전력 공급 여부를 모든 자식 Light의 enabled 값에 반영한다.
    private void SyncState(){
        for(int i = 0; i < _lights.Count; i++){
            _lights[i].enabled = _lightElectricity.IsPowered;
        }
    }

    // 디버그 점검 후 조명과 전력 참조를 초기화한다.
    void Start(){
        if(GameManager.Instance().IsDebugMode){
            OnDebugMode();
        }
        Initialize();
    }

    // 매 프레임 전력 상태에 맞춰 조명 활성화를 갱신한다.
    void Update(){
        SyncState();   
    }
}
