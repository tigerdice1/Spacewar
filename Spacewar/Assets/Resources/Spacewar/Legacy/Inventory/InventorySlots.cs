using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이전 인벤토리 슬롯의 수량만 보관하는 컴포넌트입니다.
// 현재 HUD 인벤토리에서 사용하는 ItemSlot 구조체와는 별개입니다.
public class InventorySlots : MonoBehaviour
{
    // [System.Serializable]
    // private int _id = -1;
    // private ItemBase _item;

    //아이템의 양
    private int _itemAmount;

    //인벤토리슬롯이 생성될때 일부 값을 설 정하는 생성자
    // public InventorySlot(int id, Item item, int amount){
    //     this._id = id;
    //     this._item = item;
    //     this._itemAmount = amount;
    // }
    // public Item GetItem{
    //     get => _item;
    // }

    // 외부에서 현재 보관 수량을 읽습니다.
    public int GetItemAmount{
       get => _itemAmount;
    }

    // 전달된 수량을 기존 값에 더합니다. 수량 범위 검사는 별도로 수행하지 않습니다.
    public void AddAmount(int value){
        this._itemAmount += value; 
    }
    // public int ID{
    //     set {_id = _id == -1 ? value : _id; }
    //     get {if(_id != -1) return _id; else return -1; }
    // }
}
