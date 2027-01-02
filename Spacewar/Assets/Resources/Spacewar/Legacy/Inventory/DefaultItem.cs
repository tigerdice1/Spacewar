using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//기본 오브젝트 에셋메뉴 생성
[CreateAssetMenu(fileName = "New Default Object",menuName = "Inventory System/Items/Default")]
// 이전 인벤토리 설계의 기본 아이템 에셋 형식입니다.
// 공통 데이터는 ItemObject에서 상속하며 현재 추가 동작은 없습니다.
public class DefaultItem: ItemObject
{
    
    // public void Awake(){
    //     Type = ItemType.Default;
    // }
}
