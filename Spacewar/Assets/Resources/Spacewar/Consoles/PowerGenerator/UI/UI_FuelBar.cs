using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// UI_ProgressBarBase를 상속하며 발전기의 잔여 연료 비율을 막대 크기로 표시한다.
public class UI_FuelBar : UI_ProgressBarBase
{
    [SerializeField]
    // UI_PowerGenerator가 전달하는 표시 대상 발전기.
    public PowerGenerator PowerGenerator;

    // 연료 막대만의 추가 초기화를 위한 자리이며 현재 구현은 비어 있다.
    private void Initialize(){

    }

    // 공통 진행 막대 초기화와 연료 막대 초기화를 호출한다.
    protected override void Start(){
        base.Initialize();
        Initialize();
    }

     // 매 프레임 현재 연료를 용량으로 나눈 값을 부모의 막대 갱신 메서드에 전달한다.
     protected override void Update(){
        if(PowerGenerator!= null){
            SyncProgressBar(PowerGenerator.CurrentFuel / PowerGenerator.FuelCapacity, 5f, false);
        }
    }
}
