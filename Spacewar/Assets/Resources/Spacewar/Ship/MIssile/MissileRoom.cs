using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 함선의 미사일 발사실. 문 위치와 장전 상태를 관리하고 요청 시 MissileBase 프리팹을 생성한다.
public class MissileRoom : MonoBehaviour
{
    [SerializeField]
    // 생성할 미사일에 전달할 소유 함선.
    MainShip _ownerShip;
    [SerializeField]
    float _doorTimer;
    [SerializeField]
    // 장전 과정 진행 여부. 현재 외부 장전 입력과 MissileLoader 연동은 구현되지 않았다.
    bool _isLoadingMissile;
    [SerializeField]
    bool _isMissileLoaded;
    [SerializeField]
    Transform _innerDoorLeft;
    [SerializeField]
    Transform _innerDoorRight;
    [SerializeField]
    Transform _outerDoorLeft;
    [SerializeField]
    Transform _outerDoorRight;
    Vector3 _innerDoorLeftClosedPosition;
    Vector3 _innerDoorRightClosedPosition;
    Vector3 _outerDoorLeftClosedPosition;
    Vector3 _outerDoorRightClosedPosition;
    Vector3 _innerDoorLeftOpenPosition;
    Vector3 _innerDoorRightOpenPosition;
    Vector3 _outerDoorLeftOpenPosition;
    Vector3 _outerDoorRightOpenPosition;

    [SerializeField]
    // 미사일을 생성할 위치와 부모 Transform을 제공하는 씬 오브젝트.
    GameObject _missileSpawn;
    [SerializeField]
    // 발사 시 복제할 미사일 프리팹. MissileBase 컴포넌트가 필요하다.
    GameObject _loadedMissile;

    // ShipBase가 발사 가능한 방을 고를 때 조회하는 장전 상태.
    public bool IsMissileLoaded{
        set => _isMissileLoaded = value;
        get => _isMissileLoaded;
    }

    // 이름으로 네 문을 찾고 열림·닫힘 위치를 계산한 뒤 초기 장전 상태를 반영한다.
    void Initialize(){
        _innerDoorLeft = transform.Find("Room_Missile_InnerDoorLeft");
        _innerDoorRight = transform.Find("Room_Missile_InnerDoorRight");
        _outerDoorLeft = transform.Find("Room_Missile_OuterDoorLeft");
        _outerDoorRight = transform.Find("Room_Missile_OuterDoorRight");
        _innerDoorLeftClosedPosition= _innerDoorLeft.position;
        _innerDoorRightClosedPosition = _innerDoorRight.position;
        _outerDoorLeftClosedPosition = _outerDoorLeft.position;
        _outerDoorRightClosedPosition = _outerDoorRight.position;

        _innerDoorLeftOpenPosition = new Vector3(_innerDoorLeftClosedPosition.x - 3.5f, _innerDoorLeftClosedPosition.y, _innerDoorLeftClosedPosition.z);
        _innerDoorRightOpenPosition = new Vector3(_innerDoorRightClosedPosition.x + 3.5f, _innerDoorRightClosedPosition.y, _innerDoorRightClosedPosition.z);
        _innerDoorLeftOpenPosition = new Vector3(_innerDoorLeftClosedPosition.x - 3.5f, _innerDoorLeftClosedPosition.y, _innerDoorLeftClosedPosition.z);
        _innerDoorRightOpenPosition = new Vector3(_innerDoorRightClosedPosition.x + 3.5f, _innerDoorRightClosedPosition.y, _innerDoorRightClosedPosition.z);
        _outerDoorLeftOpenPosition = new Vector3(_outerDoorLeftClosedPosition.x - 3.5f, _outerDoorLeftClosedPosition.y, _outerDoorLeftClosedPosition.z);
        _outerDoorRightOpenPosition = new Vector3(_outerDoorRightClosedPosition.x + 3.5f, _outerDoorRightClosedPosition.y, _outerDoorRightClosedPosition.z);
        _outerDoorLeftOpenPosition = new Vector3(_outerDoorLeftClosedPosition.x - 3.5f, _outerDoorLeftClosedPosition.y, _outerDoorLeftClosedPosition.z);
        _outerDoorRightOpenPosition = new Vector3(_outerDoorRightClosedPosition.x + 3.5f, _outerDoorRightClosedPosition.y, _outerDoorRightClosedPosition.z);
        if(!_isMissileLoaded){
            _innerDoorLeft.position = _innerDoorLeftOpenPosition;
            _innerDoorRight.position = _innerDoorRightOpenPosition;
            _isLoadingMissile = false;
        }
    }
    // ShipBase의 주 액션에서 호출하는 발사 진입점.
    public void LaunchMissile(){
        ExecuteMissileLaunchSequence();
    }
    // 장전되어 있으면 미사일에 소유 함선을 지정해 생성하고 장전 상태를 해제한다.
    private void ExecuteMissileLaunchSequence(){
        if(_isMissileLoaded){
            _loadedMissile.GetComponent<MissileBase>().OwnerShip = _ownerShip;
            Instantiate(_loadedMissile,_missileSpawn.transform);
            
            _isMissileLoaded = false;
        }
    }
    // 씬의 문 참조와 시작 위치를 초기화한다.
    void Start(){
        Initialize();
    }

    // 장전 플래그와 경과 시간에 따라 문을 움직인다. 실제 장전 요청을 넣는 경로는 아직 없다.
    void Update(){
        if(_isLoadingMissile && !_isMissileLoaded){
            _doorTimer += Time.deltaTime;
            _outerDoorLeft.position = Vector3.Lerp(_outerDoorLeft.position, _outerDoorLeftClosedPosition, Time.deltaTime);
            _outerDoorRight.position = Vector3.Lerp(_outerDoorRight.position, _outerDoorRightClosedPosition, Time.deltaTime);
            if(_doorTimer >= 5f){
                _innerDoorLeft.position = Vector3.Lerp(_innerDoorLeft.position, _innerDoorLeftOpenPosition, Time.deltaTime);
                _innerDoorRight.position = Vector3.Lerp(_innerDoorRight.position, _innerDoorRightOpenPosition, Time.deltaTime);
            }
            if(_doorTimer >= 10){
                _doorTimer = 0f;
                _isLoadingMissile = false;
            }
        }
        if(_isLoadingMissile){
            _doorTimer += Time.deltaTime;
            _innerDoorLeft.position = Vector3.Lerp(_innerDoorLeft.position, _innerDoorLeftClosedPosition, Time.deltaTime);
            _innerDoorRight.position = Vector3.Lerp(_innerDoorRight.position, _innerDoorRightClosedPosition, Time.deltaTime);
            if(_doorTimer >= 10){
                _isMissileLoaded = true;
                _doorTimer = 0f;
                _isLoadingMissile = false;
            }
        }
    }
}
