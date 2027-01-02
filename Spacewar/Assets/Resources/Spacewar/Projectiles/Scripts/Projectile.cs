using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Bullet_120mm의 부모. 탄환의 소유 함선·피해량·추진력·수명을 관리한다.
public class Projectile : MonoBehaviour
{
    [SerializeField]
    // Turret이 생성 직후 지정하는 소유 함선. 현재 충돌 배제 로직에는 사용하지 않는다.
    protected ShipBase _ownerShip;
    [SerializeField]
    [FormerlySerializedAs("_projectileVelocity")]
    // 시작 시 전방으로 가할 힘에 적용하는 배율. Rigidbody 질량과 함께 계산한다.
    protected float _launchForceMultiplier;
    [SerializeField]
    [FormerlySerializedAs("_projectileDamage")]
    // Asteroid가 DamageManager에 피해를 요청할 때 ProjectileDamage를 통해 읽는 피해량.
    protected float _damage;
    protected bool _isLaunched;

    [SerializeField]
    [FormerlySerializedAs("_destoryTimer")]
    // 생성 후 자동으로 파괴되기까지의 시간.
    protected float _lifetimeSeconds;

    protected float _elapsedSeconds;

    protected Rigidbody _rigidbody;

    // 탄환을 생성한 포탑이 소유 함선을 전달하는 접근자.
    public ShipBase OwnerShip{
        set => _ownerShip = value;
        get => _ownerShip;
    }

    // DamageManager가 소행성 HP에서 차감할 탄환 피해량.
    public float ProjectileDamage{
        set => _damage = value;
        get => _damage;
    }
    // 부모에서 분리하고 Rigidbody에 한 번 전방 추진력을 가한다.
    protected void Initialize(){
        this.transform.SetParent(null);
        _rigidbody= this.GetComponent<Rigidbody>();
        _rigidbody.AddRelativeForce(Vector3.forward * _launchForceMultiplier * _rigidbody.mass * 10f);
        
    }
    // 탄환 자체의 충돌 처리는 비어 있다. 현재 피해 요청은 Asteroid.OnCollisionEnter에서 시작한다.
    private void OnCollisionEnter(Collision other) {

    }
    // 탄환 게임오브젝트를 로컬에서 파괴한다.
    protected void DestroyProjectile() {
        Destroy(gameObject);
    }

    // 생성 후 추진력을 적용한다. Bullet_120mm.Start가 부모 메서드를 호출한다.
    protected virtual void Start(){
        Initialize(); 
    }

    // 경과 시간을 누적하고 지정된 수명에 도달하면 탄환을 파괴한다.
    protected void Update(){
        _elapsedSeconds += Time.deltaTime;
        if(_elapsedSeconds >= _lifetimeSeconds){
            DestroyProjectile();
        }
    }


}
