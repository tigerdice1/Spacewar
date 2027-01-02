using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// MainShip의 부모. 이동·조준·주 액션 인터페이스와 함선 상태, 미사일 발사실 목록을 제공한다.
public class ShipBase : MonoBehaviour, IMovable, IAimable, IPrimaryActions
{
    [SerializeField, Range(0, 100)]
    [FormerlySerializedAs("Throttle")]
    // 추력·속도·회전·체력 상태. 현재 Move/Look에는 실제 함선 이동 처리가 구현되지 않았다.
    private float _throttlePercent;
    public float Acceleration;
    [SerializeField]
    [FormerlySerializedAs("MaxVelocity")]
    private float _maxSpeed;
    public float ShipRotationSpeed;
    public float RotationSpeed => ShipRotationSpeed;
    public float ShipMaxHP;
    public float ShipHP;

    protected Rigidbody _rigidbody;

    [SerializeField]
    // 씬에서 연결한 전체 발사실. 기본 Ship 프리팹에서는 비어 있고 일부 씬에서 참조를 추가한다.
    protected List<MissileRoom> _missileRooms;

    [SerializeField]
    // 주 액션에서 순회할 장전된 발사실 목록. MainShip.Update가 갱신한다.
    protected List<MissileRoom> _loadedMissileRooms;
    [Tooltip("")]

    protected GameObject _targetObject;

    protected float _currentAngularSpeed;
    protected Quaternion _previousRotation;
    protected Vector3 _axis = Vector3.zero;

    protected float _angle = 0.0f;

    public float GetThrottlePercent => _throttlePercent;
    public float GetMaxSpeed => _maxSpeed;

    public float GetAngularSpeed{
        get => _currentAngularSpeed;
    }

    // 발사할 때 확인할 장전 발사실 목록을 반환한다.
    public List<MissileRoom> GetLoadedMissileRooms(){
        return _loadedMissileRooms;
    }

    public GameObject TargetObject{
        set => _targetObject = value;
        get => _targetObject;
    }

    // 등록된 발사실을 순회해 목록에 추가하고 장전되지 않은 발사실은 제거한다.
    protected void RefreshLoadedMissileRooms(){
        if(_missileRooms.Count == 0){
            return;
        }
        for(int i = 0; i < _missileRooms.Count; i++){
            if(_missileRooms[i] && !_loadedMissileRooms.Contains(_missileRooms[i])){
                _loadedMissileRooms.Add(_missileRooms[i]);
            }
            if(!_missileRooms[i].IsMissileLoaded && _loadedMissileRooms.Contains(_missileRooms[i])){
                _loadedMissileRooms.Remove(_missileRooms[i]);
            }
        } 
    }
    // 직전 회전과 현재 회전의 차이로 각속도를 계산하고 비교 기준을 갱신한다.
    protected void UpdateAngularSpeed(){
        Quaternion currentRotation = transform.rotation;
        Quaternion deltaRotation = currentRotation * Quaternion.Inverse(_previousRotation);

        deltaRotation.ToAngleAxis(out _angle, out _axis);
        _currentAngularSpeed = _angle / Time.deltaTime;
        _previousRotation = transform.rotation;
    }

    // PlayerController의 이동 입력을 받지만 현재는 방향 벡터만 계산한다. 물리 이동은 미구현이다.
    public void Move(Vector2 movementInput){
        Vector3 direction = new Vector3(
        movementInput.x,
        0f,
        movementInput.y
        );
    }

    // 조준 인터페이스 진입점. 현재 함선 회전 동작은 구현되지 않았다.
    public void Look(Vector3 targetPosition){
        
    }

    // 컨트롤러의 주 액션 시작 시 장전된 발사실에 미사일 발사를 요청한다.
    public void BeginPrimaryAction() {
        foreach (MissileRoom room in GetLoadedMissileRooms()) {
            if (room && room.IsMissileLoaded) room.LaunchMissile();
        }
    }

    // 주 액션 종료 진입점. 현재 미사일 발사는 일회성이라 추가 종료 처리가 없다.
    public void EndPrimaryAction() {
    }

    // 함선 오브젝트의 Rigidbody를 캐시한다.
    protected void Awake(){
        _rigidbody = GetComponent<Rigidbody>();
    }

    // 각속도 계산에 사용할 최초 회전을 저장한다. MainShip.Start가 호출한다.
    protected virtual void Initialize(){
        _previousRotation = transform.rotation;
    }
    // 부모의 시작 처리는 비어 있으며 실제 시작 동작은 MainShip에서 수행한다.
    protected virtual void Start(){
        
    }

    // 부모의 프레임 처리는 비어 있으며 실제 목록 갱신은 MainShip에서 수행한다.
    protected virtual void Update(){
        
    }
}
