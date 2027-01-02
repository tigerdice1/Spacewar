using PlayerInven.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Legacy 장비 아이템의 장착 상태와 개별 매개변수를 관리합니다.
// HUD 씬에서 EquipableItem이 호출하며 현재 승무원의 장착 API와는 분리되어 있습니다.
public class AgentWeapon : MonoBehaviour
{
    [SerializeField]
    private EquipableItem _weapon;

    [SerializeField]
    private Inventory _inventoryData;

    [SerializeField]
    // 장착 시 더할 보정값과 현재 무기의 개별 상태를 보관합니다.
    private List<ItemParam> _paramsToMod, _itemCurrentState;

    // 기존 무기를 인벤토리에 돌려주고 새 장비의 상태를 복사한 뒤 보정값을 적용합니다.
    public void SetWeapon(EquipableItem weaponItem,List<ItemParam> itemState){
        if(_weapon != null){
            _inventoryData.AddItem(_weapon,1 ,_itemCurrentState);
        }

        this._weapon = weaponItem;
        this._itemCurrentState = new List<ItemParam>(itemState);
        ModifyParam();
    }

    // 같은 ItemParameter를 가진 항목을 찾아 현재 값에 장비 보정값을 더합니다.
    private void ModifyParam(){
        foreach (var param in _paramsToMod){
            if(_itemCurrentState.Contains(param)){
                int index = _itemCurrentState.IndexOf(param);
                float newValue = _itemCurrentState[index].Value + param.Value;
                _itemCurrentState[index] = new ItemParam{
                    ItemParameter = param.ItemParameter,
                    Value = newValue
                };
            }
        }
    }

}
