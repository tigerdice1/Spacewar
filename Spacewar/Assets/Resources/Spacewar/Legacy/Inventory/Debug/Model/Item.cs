using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PlayerInven.Model
{
    // Legacy 인벤토리의 공통 아이템 에셋입니다. 이름·설명·이미지·겹침 규칙을 정의합니다.
    // 현재 게임의 CustomTypes.ItemData와는 별도의 데이터 모델입니다.
    public abstract class Item : ScriptableObject
    {
        [SerializeField]
        // 같은 아이템을 한 슬롯에 여러 개 보관할 수 있는지 결정합니다.
        private bool _isStackable;

        [SerializeField]
        // 겹쳐 보관하는 한 슬롯의 최대 수량입니다.
        private int _maxStackSize =1;

        [SerializeField]
        private string _name;

        [SerializeField]
        [field: TextArea]
        private string _description;

        [SerializeField]
        private Sprite _itemImage;

        // 슬롯에 아이템을 넣을 때 복사할 기본 매개변수 목록입니다.
        public List<ItemParam> DefaultParameterList;

        public bool GetIsStackable{   
            get => _isStackable; 
        }

        // 같은 아이템 에셋인지 비교할 때 사용하는 Unity 오브젝트 식별자입니다.
        public EntityId GetID => GetEntityId();

        public int MaxStackSize{
            get => _maxStackSize;
            set => _maxStackSize = value;
        }

        public string Name{
            get => _name;
            set => _name = value;
        }

        public string Description{
            get => _description;
            set => _description = value;
        }

        public Sprite ItemImage{
            get => _itemImage;
            set => _itemImage = value;
        }
        

    }

    [Serializable]
    // 아이템별 매개변수 에셋과 수치의 쌍입니다. 같은 종류인지는 값이 아닌 에셋 참조로 판단합니다.
    public struct ItemParam : IEquatable<ItemParam>
    {
        [SerializeField]
        private ItemParameter _itemParameter;
        [SerializeField]
        private float _value;

        // 현재 수치와 무관하게 ItemParameter 참조가 같은지 비교합니다.
        public bool Equals(ItemParam other){
            return other._itemParameter ==_itemParameter;
        }

        public ItemParameter ItemParameter{
            get => _itemParameter;
            set => _itemParameter = value;
        }

        public float Value{
            get => _value;
            set => _value = value;
        }
    }
}