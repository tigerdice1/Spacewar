using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 추상 클래스 생성
// 이전 인벤토리 에셋의 공통 데이터 정의입니다. DefaultItem이 상속합니다.
// PlayerInven.Model.Item이나 현재 PickableItem.ItemInfo와 다른 데이터 형식입니다.
public abstract class ItemObject : ScriptableObject{
    [SerializeField]
    // 이전 설계의 아이템 식별자입니다.
    private int _id;
    [SerializeField]
    // 아이템 목록에서 표시하려던 이미지입니다.
    private Sprite _uiDisplay;
    [SerializeField]
    // 기존 직렬화 필드의 형식은 ItemType 열거형이 아닌 EnumTypes 컴포넌트 참조입니다.
    private EnumTypes _type;
    [SerializeField]
    [TextArea(15,20)]
    // 인스펙터에서 작성하는 아이템 설명입니다.
    private string _description;
    [SerializeField]
    // 아이템에 연결된 보정 효과 컴포넌트 목록입니다.
    private List<ItemBuffs> _buffs;

    public EnumTypes Type{
        get => _type;
    }
    // public ItemBase CreateItem(){
    //     ItemBase _newItem = new ItemBase(this);
    //     return _newItem;
    // }
}
