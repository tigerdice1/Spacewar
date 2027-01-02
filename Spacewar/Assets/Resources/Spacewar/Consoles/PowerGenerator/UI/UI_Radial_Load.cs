using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// UI_RadialBase를 상속하는 부하계. 연결된 발전기의 부하율을 바늘 각도로 표시한다.
public class UI_Radial_Load : UI_RadialBase
{
    
    // PowerGenerator에서 값을 받는 변수
    public PowerGenerator PowerGenerator; // PowerGenerator 스크립트 참조
    // 부하계의 추가 시작 처리는 현재 없다. 발전기 참조는 UI_PowerGenerator가 연결한다.
    void Start()
    {
        
    }

    // 현재 부하율과 정격 출력 기반 상한을 부모의 계기 회전 메서드에 전달한다.
    void Update(){
        if (PowerGenerator != null){
            UpdateRotation(PowerGenerator.LoadPercent, 0f, PowerGenerator.RatedPower * 1.2f, false);
        }
    }
}
