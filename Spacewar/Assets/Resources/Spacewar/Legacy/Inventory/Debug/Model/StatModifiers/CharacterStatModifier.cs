using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Legacy 소비 아이템이 캐릭터에 적용할 능력치 변경 동작의 공통 계약입니다.
public abstract class CharacterStatModifier : ScriptableObject
{
    // 대상 캐릭터와 적용 수치를 받아 구체적인 능력치 변경을 파생 클래스에 맡깁니다.
    public abstract void AffectCharacter(GameObject character,float val);
}
