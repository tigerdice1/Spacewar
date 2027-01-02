using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerInven.Model{
    [CreateAssetMenu]
    // Legacy 장비 아이템입니다. AgentWeapon에 장착을 요청하는 아이템 동작을 제공합니다.
    public class EquipableItem : Item, IDestroyableItem, IItemAction{
        public string ActionName => "Equip";
        
        private AudioClip _actionSFX;

        public AudioClip ActionSFX{
            get => _actionSFX;
            set => _actionSFX = value;
        }

        // AgentWeapon이 있으면 개별 상태 또는 기본 매개변수로 장착하고 성공 여부를 반환합니다.
        public bool PerformAction(GameObject character,List<ItemParam> itemState = null){
            AgentWeapon weaponSystem = character.GetComponent<AgentWeapon>();
            if(weaponSystem != null){
                weaponSystem.SetWeapon(this, itemState == null ? 
                    DefaultParameterList : itemState);
                return true;
            }
            return false;
        }
    }
}