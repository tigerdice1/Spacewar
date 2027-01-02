using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 소행성의 초기 크기·운동·체력을 설정하고 탄환 충돌 시 자신의 DamageManager로 피해를 처리한다.
public class Asteroid : MonoBehaviour
{
    [Tooltip("소행성의 초기 방향을 지정하는 변수입니다. 자동으로 지정됩니다.")]
    private Vector3 _moveDirection;
    [Tooltip("소행성의 초기 속도입니다.")]
    private float _moveSpeed;
    [SerializeField]
    [Tooltip("소행성의 초기 체력입니다.")]
    private float _asteroidHP;

    private Rigidbody _rigidbody;

    // 전역 매니저가 아니라 Initialize에서 이 소행성에 추가하는 피해 처리 컴포넌트.
    private DamageManager _damageManager;

    // DamageManager가 탄환 피해량을 차감하는 체력 접근자.
    public float AsteroidHP{
        set => _asteroidHP = value;
        get => _asteroidHP;
    }

    // 크기와 질량·HP를 정하고 무작위 힘과 회전력을 준다. 피해 처리 컴포넌트도 동적으로 추가한다.
    private void Initialize(){
        _rigidbody = GetComponent<Rigidbody>();
        float scale = Random.Range(1f, 50f);
        _rigidbody.mass = scale * 100f;
        _asteroidHP = _rigidbody.mass;
        this.transform.localScale = new Vector3(scale, scale, scale);
        _damageManager = gameObject.AddComponent<DamageManager>();
        _moveSpeed = Random.Range(0f, 1000f);
        _moveDirection = new Vector3(Random.Range(0f,1f), 0f, Random.Range(0f,1f));
        _rigidbody.AddForce(_moveDirection * _moveSpeed);
        _rigidbody.AddTorque(new Vector3(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f)));
    }

    // Projectile 태그의 충돌만 DamageManager에 전달한다. 함선과의 충돌 피해는 미구현이다.
    private void OnCollisionEnter(Collision other){
        if(other.collider.CompareTag("MainShip")){

        }
        else if(other.collider.CompareTag("Projectile")){
            _damageManager.Damage(other.transform.gameObject, this.gameObject);
            
        }
    }

    // 계속 겹쳐 있는 동안의 추가 피해 처리는 현재 없다.
    private void OnCollisionStay(Collision overlappedObject){ 
    }
    
    
    // 생성 시 무작위 외형·운동 상태와 피해 처리 컴포넌트를 초기화한다.
    void Start(){
        Initialize();
    }

    // 체력이 소진되면 소행성 오브젝트를 파괴한다.
    void Update()
    {
        if(this._asteroidHP <= 0){
            Destroy(this.gameObject);
        }
    }
}
