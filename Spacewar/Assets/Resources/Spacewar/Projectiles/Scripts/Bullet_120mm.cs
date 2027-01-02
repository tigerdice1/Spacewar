using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// BULLET 프리팹에 붙는 120mm 탄환. 이동·피해량·수명은 부모 Projectile이 제공한다.
public class Bullet_120mm : Projectile
{
    // 부모의 시작 처리를 호출해 Rigidbody에 추진력을 적용한다.
    void Start(){
        base.Start();
    }

    // 부모의 프레임 처리를 호출해 수명과 자동 파괴를 관리한다.
    void Update(){
        base.Update();
    }
}
