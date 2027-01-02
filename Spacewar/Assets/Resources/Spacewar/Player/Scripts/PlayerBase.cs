using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

// 승무원의 물리 이동, 방향 전환, 접촉 이벤트와 인벤토리 데이터를 제공하는 기반 클래스이다.
public class PlayerBase : MonoBehaviour, IMovable, IAimable, IPrimaryActions
{
    #region Public Variables

    
    public bool IsPickingUpItem;
    // HUD가 매 프레임 읽는 슬롯 데이터이다. ItemData의 ID가 0이면 빈 슬롯으로 취급한다.
    public List<CustomTypes.ItemData> Inventory = new List<CustomTypes.ItemData>();

    // 장비 생성 위치와 현재 장착 오브젝트를 보관한다.
    public Transform HandBone;
    public Transform AttachedItem;

    // PlayerController가 구독하여 승무원 주변 설비·아이템의 사용 범위를 판단한다.
    public event Action<Collider> OnObjectEnteredTrigger;
    public event Action<Collider> OnObjectExitedTrigger;

    #endregion Public Variables

    #region Private Variables

    private float _skillRepair;
    private float _maxHP;
    private float _currentHP;
    // 기존 프리팹의 이동·회전 속도 필드명을 유지해 이전 설정을 읽는다.
    [UnityEngine.Serialization.FormerlySerializedAs("PlayerSpeed")]
    [SerializeField, Min(0f)] private float _speed = 10f;
    [UnityEngine.Serialization.FormerlySerializedAs("PlayerRotationSpeed")]
    [SerializeField, Min(0f)] private float _rotationSpeed = 10f;
    private Animator _animator;
    private Rigidbody _rigidbody;

    #endregion Private Variables

    #region Private Methods
    // 승무원의 트리거 진입을 외부 컨트롤러에 전달한다.
    private void OnTriggerEnter(Collider other){
        Debug.Log("TriggerEnter");
        OnObjectEnteredTrigger?.Invoke(other);
    }
    // 승무원의 트리거 이탈을 전달하여 사용 중인 설비의 범위를 다시 판단하게 한다.
    private void OnTriggerExit(Collider other){
        Debug.Log("TriggerExit");
        OnObjectExitedTrigger?.Invoke(other);
    }

    #endregion Private Methods

    #region Protected Methods
    // Animator와 Rigidbody를 확보하고 인벤토리에 빈 슬롯 10개를 추가한다. 기본 Awake에서 호출된다.
    protected virtual void Initialize(){
        _animator = this.GetComponent<Animator>();
        _rigidbody = this.GetComponent<Rigidbody>();
        CustomTypes.ItemData blankItem = new CustomTypes.ItemData(null, 0, null);
        for(int i = 0; i < 10; i++){
            Inventory.Add(blankItem);
        }
    }
    // 사망 처리의 확장 지점이다. 현재는 로그만 남긴다.
    protected virtual void Die(){
        Debug.Log("Died");
    }
    // 파생 승무원에서도 사용할 공통 컴포넌트와 슬롯 데이터를 초기화한다.
    protected virtual void Awake(){
        Initialize();
    }

    #endregion Protected Methods

    #region Public Methods
    
    // 내려놓기 애니메이션을 요청하고 현재 장착 오브젝트를 제거한다. 현재 G키 이벤트와는 미연결이다.
    public virtual void DropItemAnimation(){
        _animator.SetTrigger("DropItem");
        if(AttachedItem != null){
            AttachedItem.GetComponent<PickableItem>().DestroyItem();
            AttachedItem = null;
        }
    }
    // 선택 슬롯의 아이템을 손 위치에 생성한다. 현재 F키 이벤트에서 이 메서드까지 이어지는 구독자는 없다.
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


    // 입력을 정규화해 수평 속도를 적용하고 수직 속도는 보존한다. 키네마틱 Rigidbody는 이동시키지 않는다.
    public void Move(Vector2 movementInput){
        if (!_rigidbody || _rigidbody.isKinematic) return;
        Vector2 horizontal = Vector2.ClampMagnitude(movementInput, 1f) * _speed;
        _rigidbody.linearVelocity = new Vector3(horizontal.x, _rigidbody.linearVelocity.y, horizontal.y);
        if (_animator && _animator.runtimeAnimatorController) UpdateAnimation();
    }

    // 대상 지점을 향해 수평으로 회전한다. 회전 속도는 초당 각도이며 고정 시간 간격을 곱한다.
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

    // 승무원의 좌클릭 시작 동작을 위한 인터페이스 구현이다. 현재 구체적인 행동은 비어 있다.
    public void BeginPrimaryAction(){

    }

    // 승무원의 좌클릭 종료 동작을 위한 확장 지점이다.
    public void EndPrimaryAction(){

    }

    // 월드 속도를 승무원 기준 앞뒤·좌우 속도로 바꿔 Animator 파라미터에 전달한다.
    public void UpdateAnimation(){
        Vector3 localVelocity = transform.InverseTransformDirection(_rigidbody.linearVelocity);
        float forwardSpeed = localVelocity.z;
        float lateralSpeed = localVelocity.x;
        _animator.SetFloat("ForwardSpeed", forwardSpeed);
        _animator.SetFloat("LateralSpeed", lateralSpeed);
    }

    #endregion Public Methods
}
