using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableItem : MonoBehaviour
{
    /* 새로운 아이템을 추가할 때 필히 ItemManager에 프리펩 경로를 추가해주세요.*/
    #region Public Variables

    public CustomTypes.ItemData ItemInfo;
    public bool IsAttached = false;

    #endregion Public Variables

    #region Protected Variables
    [SerializeField]
    protected Rigidbody _rigidbody;
    protected BoxCollider _boxCollider;

    #endregion Protected Variables


    #region Protected Methods
    
    protected virtual void Initialize(){
        _rigidbody = gameObject.GetComponent<Rigidbody>();
        _boxCollider = gameObject.GetComponent<BoxCollider>();
    }

    #endregion Protected Methods
    
    #region Public Methods
    public void PickupItem(PlayerBase targetPlayer, int targetInventoryIndex){
        if(targetPlayer.Inventory[targetInventoryIndex].ID == 0 && !IsAttached){
            targetPlayer.Inventory[targetInventoryIndex] = ItemInfo;
            DestroyItem();
        }
    }

    public virtual void UseItem(Transform ownPlayer, Transform targetTransform){

    }
    public virtual void DropItem(Transform transform){
        ItemManager.Instance().InstantiateItem(ItemInfo.ID, transform.position, transform.rotation);
        DestroyItem();
    }

    public void DestroyItem(){
        Destroy(gameObject);
    }
    public void RemovePhysics(){
        _rigidbody.isKinematic = true;
        _rigidbody.useGravity = false;
        Destroy(_boxCollider);
    }
    #endregion Public Methods

    protected virtual void Awake(){
        Initialize();
    }
    // Start is called before the first frame update
    protected virtual void Start(){
        if(IsAttached) {
            RemovePhysics();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected void FixedUpdate(){

    }
}
