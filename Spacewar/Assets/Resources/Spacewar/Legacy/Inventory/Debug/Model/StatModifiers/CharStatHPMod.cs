using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
// Legacy 체력 변경 효과입니다. 현재 실제 체력 증가 호출은 주석 처리되어 있습니다.
public class CharStatHPMod : CharacterStatModifier
{
    // 대상의 Human을 찾지만 AddHealth를 호출하지 않아 현재는 체력이 바뀌지 않습니다.
    public override void AffectCharacter(GameObject character,float val){
        Human health =  character.GetComponent<Human>();
        if(health != null){
            //health.AddHealth((int)val);
        }
    }
}
