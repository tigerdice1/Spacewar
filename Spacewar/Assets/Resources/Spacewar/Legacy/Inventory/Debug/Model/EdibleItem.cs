using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerInven.Model
{
    [CreateAssetMenu]
    // Legacy 소비 아이템입니다. 사용 시 등록된 능력치 변경 효과들을 대상에게 전달합니다.
    public class EdibleItem : Item, IDestroyableItem, IItemAction
    {
        [SerializeField]
        // 하나의 소비 아이템에 연결된 효과 에셋과 적용 수치 목록입니다.
        private List<ModifierData> _modifierData = new List<ModifierData>();

        public string ActionName =>"Consume";

        private AudioClip _actionSFX;

        public AudioClip ActionSFX{
            get => _actionSFX;
            set => _actionSFX = value;
        }

        // 각 효과의 AffectCharacter를 호출합니다. 수량 제거는 InventoryController에서 처리합니다.
        public bool PerformAction(GameObject character,List<ItemParam> itemState = null){
            foreach(ModifierData data in _modifierData){
                data.StatModifier.AffectCharacter(character,data.Value);
            }
            return true;
        }
    }

    // 사용 요청 시 InventoryController가 수량을 하나 제거하도록 표시하는 마커 인터페이스입니다.
    public interface IDestroyableItem{

    }

    // Legacy 아이템의 표시 이름·효과음·실행 동작을 제공하는 계약입니다.
    public interface IItemAction{
        
        public string ActionName{ get; }
        public AudioClip ActionSFX{ get; }
        bool PerformAction(GameObject character,List<ItemParam> itemState);

    }

    [Serializable]
    // 능력치 변경 에셋과 해당 효과에 전달할 값을 함께 직렬화합니다.
    public class ModifierData{
        [SerializeField]
        private CharacterStatModifier _statModifier;
        [SerializeField]
        private float _value;

        public CharacterStatModifier StatModifier{
            get => _statModifier;
            set => _statModifier = value;
        }
        public float Value{
            get =>_value;
            set =>_value = value;
        }
    }
}
