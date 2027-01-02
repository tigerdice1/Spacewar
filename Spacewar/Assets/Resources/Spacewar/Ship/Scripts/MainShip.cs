using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// ShipBase를 상속해 Ship 프리팹에 붙는 실제 함선 컴포넌트. 발사실 상태와 각속도를 갱신한다.
public class MainShip : ShipBase{

    
    
    // 부모의 초기화로 각속도 계산 기준 회전을 저장한다.
    void Start(){
        base.Initialize();
    }

    // 매 프레임 장전된 미사일 발사실 목록을 갱신한다.
    void Update(){
        RefreshLoadedMissileRooms();
        
    }
    // 물리 프레임마다 현재 회전으로 함선 각속도를 계산한다.
    void FixedUpdate(){
        UpdateAngularSpeed();
        //ReverseThruster();
    }
}
