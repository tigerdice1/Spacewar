using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// UI_RadialBase를 상속하는 온도계. 임계 온도 대비 현재 온도를 백분율로 표시한다.
public class UI_Radial_Temperature : UI_RadialBase
{
    public PowerGenerator PowerGenerator; // PowerGenerator 스크립트 참조
    // 온도계의 추가 시작 처리는 현재 없다. 발전기 참조는 UI_PowerGenerator가 연결한다.
    void Start()
    {
        
    }

    // 발전기가 연결되어 있으면 온도 비율을 부모의 전체 구간 회전 방식으로 전달한다.
    void Update(){
        if (PowerGenerator != null){
            UpdateRotation(PowerGenerator.CurrentTemperature / PowerGenerator.CriticalTemperature * 100f, 0f, PowerGenerator.CriticalTemperature, true);
        }
    }
}
