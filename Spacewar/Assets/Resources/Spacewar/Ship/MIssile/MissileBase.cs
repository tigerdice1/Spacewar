using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// MissileRoom이 생성하는 미사일 컴포넌트. 전용 추진력으로 비행하며 Projectile을 상속하지 않는다.
public class MissileBase : MonoBehaviour
{
    [SerializeField]
    // 발사실이 전달하는 소유 함선. 현재 DamageManager에는 미사일 피해 분기가 없다.
    protected MainShip _ownerShip;
    protected float _missileVelocity;
    protected float _missileDamage;

    protected float _rotationSpeed;

    // 추적 대상용 필드. 현재 Update에는 유도·추적 동작이 구현되지 않았다.
    protected GameObject _target;

    protected bool _isLaunched;

    // 발사 전에 MissileRoom이 소유 함선을 지정하는 접근자.
    public MainShip OwnerShip{
        set => _ownerShip = value;
        get => _ownerShip;
    }
    // 발사실 부모에서 분리하고 미사일의 기본 수치와 발사 상태를 설정한다.
    protected virtual void Initialize(){
        this.transform.SetParent(null);
        _missileDamage = 1.0f;
        _missileVelocity = 50.0f;
        _rotationSpeed = 2.0f;
        _isLaunched = true;
    }

    // 생성 후 첫 프레임 전에 미사일 발사 상태를 초기화한다.
    protected void Start(){
        Initialize();
    }

    // 발사 상태이면 로컬 위쪽 방향으로 힘을 가한다. 충돌 피해와 수명 처리는 아직 없다.
    protected void Update(){
        if(_isLaunched){
            Rigidbody rid = this.GetComponent<Rigidbody>();
            rid.AddRelativeForce(Vector3.up * _missileVelocity);
            //rid.AddRelativeTorque(Vector3.up * _rotationSpeed);
        }
    }
}
