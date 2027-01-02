using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이전 인벤토리에서 사용하던 아이템 분류와 능력치 종류를 모아 둡니다.
public class EnumTypes : MonoBehaviour
{
    // 아이템을 음식, 장비, 일반 항목으로 분류합니다.
    public enum ItemType{
        Food,
        Equipment,
        Default
    }

    // 아이템 보정 효과가 대상으로 삼을 능력치의 종류입니다.
    public enum Attributes{
        Agility,
        Intellect,
        Stamina,
        Strength
    }
}
