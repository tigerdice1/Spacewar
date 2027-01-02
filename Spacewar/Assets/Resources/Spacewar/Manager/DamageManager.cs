using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 공격자·피격 대상 조합에 따라 피해를 적용하는 보조 클래스이다. 현재는 투사체가 소행성을 때리는 경우만 처리한다.
public class DamageManager : MonoBehaviour
{
    // Projectile의 피해량을 AsteroidHP에서 차감한다. 다른 대상 조합은 현재 처리하지 않는다.
    public void Damage(GameObject attacker, GameObject victim){
        if(attacker.GetComponent<Projectile>() && victim.GetComponent<Asteroid>()){
            victim.GetComponent<Asteroid>().AsteroidHP -= attacker.GetComponent<Projectile>().ProjectileDamage;
        }
    }
    // 초기화가 필요할 때 사용할 빈 생명주기 메서드이다.
    void Start()
    {
        
    }

    // 주기적 피해 처리는 아직 없으며 현재는 외부 Damage 호출만 처리한다.
    void Update()
    {
        
    }
}
