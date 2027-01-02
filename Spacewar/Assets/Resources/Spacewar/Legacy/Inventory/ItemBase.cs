using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이전 아이템 인스턴스 설계의 이름·식별자·보정 효과 저장 틀입니다.
// 복사 생성 코드는 주석 상태이며 현재 인벤토리 입력 흐름과 연결되어 있지 않습니다.
public class ItemBase : MonoBehaviour{
    // 아이템의 표시 이름, 식별자, 보정 효과 목록을 보관하려던 필드입니다.
    private string _name;
    private int _id;
    private List<ItemBuffs> _buffs;

    
    // private Item(ItemBase item){
    //     this._name = item.name;
    //     this._id = item._id;
    //     this._buffs = new ItemBuff[item._buffs.Length];

    //     for(int i = 0;i < _buffs.Length;i++){
    //         _buffs[i] = new ItemBuff(item._buffs[i]._min, item._buffs[i]._max)
    //         {
    //             _attribute = item._buffs[i]._attribute
    //         };
    //     }
    // }
}
