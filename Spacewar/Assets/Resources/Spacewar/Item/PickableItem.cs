using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Driver·Wrench의 부모. 아이템 정보, 획득·생성·파괴와 장착 시 물리 제거 동작을 제공한다.
public class PickableItem : MonoBehaviour
{
    /* 새로운 아이템을 추가할 때 필히 ItemManager에 프리펩 경로를 추가해주세요.*/
    #region Public Variables

    // ItemManager가 ID로 프리팹을 찾고 PlayerBase 인벤토리에 보관하는 아이템 데이터.
    public CustomTypes.ItemData ItemInfo;
    // 손 등에 부착된 아이템 여부. true이면 시작 시 물리를 제거하고 근처 아이템 탐색에서 제외된다.
    public bool IsAttached = false;

    #endregion Public Variables

    #region Protected Variables
    [SerializeField]
    protected Rigidbody _rigidbody;
    protected BoxCollider _boxCollider;

    #endregion Protected Variables


    #region Protected Methods
    
    // 이 아이템의 Rigidbody와 BoxCollider를 캐시한다.
    protected virtual void Initialize(){
        _rigidbody = gameObject.GetComponent<Rigidbody>();
        _boxCollider = gameObject.GetComponent<BoxCollider>();
    }

    #endregion Protected Methods
    
    #region Public Methods
    // 대상 슬롯이 비어 있고 장착되지 않은 아이템이면 데이터를 옮긴 뒤 월드 오브젝트를 제거한다.
    // 현재 PlayerController의 상호작용 입력에서는 이 메서드를 호출하지 않는다.
    public void PickupItem(PlayerBase targetPlayer, int targetInventoryIndex){
        if(targetPlayer.Inventory[targetInventoryIndex].ID == 0 && !IsAttached){
            targetPlayer.Inventory[targetInventoryIndex] = ItemInfo;
            DestroyItem();
        }
    }

    // 도구별 사용 동작을 위한 확장 지점. 기본 구현은 비어 있다.
    public virtual void UseItem(Transform ownPlayer, Transform targetTransform){

    }
    // ItemManager로 같은 ID의 새 월드 아이템을 생성한 뒤 기존 오브젝트를 제거한다.
    public virtual void DropItem(Transform transform){
        ItemManager.Instance().InstantiateItem(ItemInfo.ID, transform.position, transform.rotation);
        DestroyItem();
    }

    // 현재 아이템 게임오브젝트를 파괴한다.
    public void DestroyItem(){
        Destroy(gameObject);
    }
    // 장착한 아이템이 독립적으로 떨어지거나 충돌하지 않도록 Rigidbody와 BoxCollider를 정리한다.
    public void RemovePhysics(){
        _rigidbody.isKinematic = true;
        _rigidbody.useGravity = false;
        Destroy(_boxCollider);
    }
    #endregion Public Methods

    // 생성 시 아이템 물리 컴포넌트 참조를 초기화한다.
    protected virtual void Awake(){
        Initialize();
    }
    // 장착 상태로 시작한 아이템이면 물리 동작을 제거한다.
    protected virtual void Start(){
        if(IsAttached) {
            RemovePhysics();
        }
    }

    // 아이템 공통의 프레임별 추가 동작은 현재 없다.
    void Update()
    {
        
    }

    // 아이템 공통의 물리 프레임별 추가 동작은 현재 없다.
    protected void FixedUpdate(){

    }
}
