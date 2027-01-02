using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class PlayerBase : MonoBehaviour, IMovable, IAimable, IPrimaryActions
{
    #region Public Variables

    
    public bool IsPickingUpItem;
    public List<CustomTypes.ItemData> Inventory = new List<CustomTypes.ItemData>();

    public Transform HandBone;
    public Transform AttachedItem;

    public event Action<Collider> OnObjectEnteredTrigger;
    public event Action<Collider> OnObjectExitedTrigger;

    #endregion Public Variables

    #region Private Variables

    private float _skillRepair;
    private float _maxHP;
    private float _currentHP;
    [UnityEngine.Serialization.FormerlySerializedAs("PlayerSpeed")]
    [SerializeField, Min(0f)] private float _speed = 10f;
    [UnityEngine.Serialization.FormerlySerializedAs("PlayerRotationSpeed")]
    [SerializeField, Min(0f)] private float _rotationSpeed = 10f;
    private Animator _animator;
    private Rigidbody _rigidbody;

    #endregion Private Variables

    #region Private Methods
    private void OnTriggerEnter(Collider other){
        Debug.Log("TriggerEnter");
        OnObjectEnteredTrigger?.Invoke(other);
    }
    private void OnTriggerExit(Collider other){
        Debug.Log("TriggerExit");
        OnObjectExitedTrigger?.Invoke(other);
    }

    #endregion Private Methods

    #region Protected Methods
    protected virtual void Initialize(){
        _animator = this.GetComponent<Animator>();
        _rigidbody = this.GetComponent<Rigidbody>();
        CustomTypes.ItemData blankItem = new CustomTypes.ItemData(null, 0, null);
        for(int i = 0; i < 10; i++){
            Inventory.Add(blankItem);
        }
    }
    protected virtual void Die(){
        Debug.Log("Died");
    }
    protected virtual void Awake(){
        Initialize();
    }

    #endregion Protected Methods

    #region Public Methods
    
    public virtual void DropItemAnimation(){
        _animator.SetTrigger("DropItem");
        if(AttachedItem != null){
            AttachedItem.GetComponent<PickableItem>().DestroyItem();
            AttachedItem = null;
        }
    }
    public virtual void EquipItemAnimation(int inventoryIndex){
        _animator.SetTrigger("EquipItem");
        if(AttachedItem != null){
            AttachedItem.GetComponent<PickableItem>().DestroyItem();
        }
        if(Inventory[inventoryIndex].ID == 0){
            return;
        }
        AttachedItem = ItemManager.Instance().InstantiateItem(Inventory[inventoryIndex].ID, HandBone.position, HandBone.rotation * Quaternion.Euler(0.0f, -90f, 0.0f)).transform;

    }


    public void Move(Vector2 movementInput){
        if (!_rigidbody || _rigidbody.isKinematic) return;
        Vector2 horizontal = Vector2.ClampMagnitude(movementInput, 1f) * _speed;
        _rigidbody.linearVelocity = new Vector3(horizontal.x, _rigidbody.linearVelocity.y, horizontal.y);
        if (_animator && _animator.runtimeAnimatorController) UpdateAnimation();
    }

    public void Look(Vector3 targetPosition){

        Vector3 direction = targetPosition - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion nextRotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            _rotationSpeed * Time.fixedDeltaTime
        );

        transform.rotation = nextRotation;
    }

    public void BeginPrimaryAction(){

    }

    public void EndPrimaryAction(){

    }

    public void UpdateAnimation(){
        Vector3 localVelocity = transform.InverseTransformDirection(_rigidbody.linearVelocity);
        float forwardSpeed = localVelocity.z;
        float lateralSpeed = localVelocity.x;
        _animator.SetFloat("ForwardSpeed", forwardSpeed);
        _animator.SetFloat("LateralSpeed", lateralSpeed);
    }

    #endregion Public Methods
}
