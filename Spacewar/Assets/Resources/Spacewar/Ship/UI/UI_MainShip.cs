using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using TMPro;
// UI_Base를 상속하는 함선 정보 화면. 연결된 MainShip의 스로틀과 Rigidbody 속도를 표시한다.
public class UI_MainShip : UI_Base
{
    // 씬에서 연결한 표시 대상 함선. 현재 컨트롤러의 콘솔 점유 코드에는 이 화면을 여는 호출이 없다.
    public MainShip Ship;
    public TextMeshProUGUI ThrottleText;
    public TextMeshProUGUI VelocityText;
    [SerializeField]
    [FormerlySerializedAs("Throttle")]
    private float _throttlePercent;
    private Rigidbody _rigidbody;

    // 스로틀 텍스트가 연결되어 있으면 함선의 현재 스로틀 비율(%)을 표시한다.
    void UpdateThrottleText(){
        if (ThrottleText != null){
            _throttlePercent = Ship.GetThrottlePercent;
            
            ThrottleText.text = "Throttle: " + _throttlePercent;
        }
    }
    // 속도 텍스트가 연결되어 있으면 Rigidbody의 속력 크기를 표시한다.
    void UpdateVelocityText(){
        if (VelocityText != null){
            _throttlePercent = Ship.GetThrottlePercent;
            
            VelocityText.text = "Velocity: " + _rigidbody.linearVelocity.magnitude;
        }
    }
    // 부모의 CanvasGroup 초기화 후 연결된 함선에서 Rigidbody를 얻는다.
    protected override void Start(){
        base.Start();
        if(Ship != null){
            _rigidbody = Ship.gameObject.GetComponent<Rigidbody>();
        }
    }

    // 매 프레임 스로틀과 속도 표시를 갱신한다.
    void Update(){
        UpdateThrottleText();
        UpdateVelocityText();
    }
}
