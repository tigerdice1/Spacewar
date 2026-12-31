using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Realtime;
using Photon.Pun;
using System;

public class PlayerBase : MonoBehaviourPunCallbacks, IMovable, IAimable, IPrimaryActions, IPunObservable
{
    #region Public Variables

    
    public bool IsPickingUpItem;
    public PlayerController PlayerController;
    public List<CustomTypes.ItemData> Inventory = new List<CustomTypes.ItemData>();

    public Transform HandBone;
    public Transform AttachedItem;

    public event Action<Collider> OnObjectEnteredTrigger;
    public event Action<Collider> OnObjectExitedTrigger;

    #endregion Public Variables
    protected Vector3 _networkPosition;
    protected Quaternion _networkRotation;

    #region Private Variables

    private float _skillRepair;
    private float _maxHP;
    private float _currentHP;
    private float _speed;
    private float _rotationSpeed;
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
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info){
        if ( stream.IsWriting )
        {
            stream.SendNext(_rigidbody.position);
            stream.SendNext(_rigidbody.rotation);
            stream.SendNext(_rigidbody.linearVelocity);
        }
        else if ( stream.IsReading )
        {
            _networkPosition = (Vector3) stream.ReceiveNext();
            _networkRotation = (Quaternion) stream.ReceiveNext();
            _rigidbody.linearVelocity = (Vector3) stream.ReceiveNext();

            float lag = Mathf.Abs((float) (PhotonNetwork.Time - info.SentServerTime));
            _rigidbody.position += _rigidbody.linearVelocity * lag;
        }
    }
    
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


        photonView.RPC("SetItemAttachment", RpcTarget.AllBuffered, AttachedItem.GetComponent<PhotonView>().ViewID);
    
    }


    [PunRPC]
    public void SetItemAttachment(int itemPhotonViewID){
    // 전송받은 ID를 사용해 해당 아이템을 찾음
    PhotonView itemPhotonView = PhotonView.Find(itemPhotonViewID);

    if (itemPhotonView != null){
        AttachedItem = itemPhotonView.transform;
        var pickableItem = AttachedItem.GetComponent<PickableItem>();

        if (pickableItem != null){
            pickableItem.IsAttached = true;
        }

        AttachedItem.SetParent(HandBone); // 부모 설정도 동기화
    }
    else{
        Debug.LogWarning("AttachedItem을 찾을 수 없습니다. 아이템이 아직 동기화되지 않았을 수 있습니다.");
    }
    }

    public void Move(Vector2 movementInput){
        Vector3 direction = new Vector3(
            movementInput.x,
            0f,
            movementInput.y
        );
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

    public void UpdateAnimation(PlayerController controller){
        Vector3 localVelocity = transform.InverseTransformDirection(_rigidbody.linearVelocity);
        float forwardSpeed = localVelocity.z;
        float lateralSpeed = localVelocity.x;
        _animator.SetFloat("ForwardSpeed", forwardSpeed);
        _animator.SetFloat("LateralSpeed", lateralSpeed);
    }

    #endregion Public Methods

    private void FixedUpdate(){
        /*
        if(_rigidbody == null) return;
        if (!photonView.IsMine){
            _rigidbody.position = Vector3.MoveTowards(_rigidbody.position, _networkPosition, Time.fixedDeltaTime);
            _rigidbody.rotation = Quaternion.RotateTowards(_rigidbody.rotation, _networkRotation, Time.fixedDeltaTime * 100.0f);
        }
        */
    }
}
