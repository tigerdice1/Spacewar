using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    protected ShipBase _ownerShip;
    [SerializeField]
    [FormerlySerializedAs("_projectileVelocity")]
    protected float _launchForceMultiplier;
    [SerializeField]
    [FormerlySerializedAs("_projectileDamage")]
    protected float _damage;
    protected bool _isLaunched;

    [SerializeField]
    [FormerlySerializedAs("_destoryTimer")]
    protected float _lifetimeSeconds;

    protected float _elapsedSeconds;

    protected Rigidbody _rigidbody;

    public ShipBase OwnerShip{
        set => _ownerShip = value;
        get => _ownerShip;
    }

    public float ProjectileDamage{
        set => _damage = value;
        get => _damage;
    }
    protected void Initialize(){
        this.transform.SetParent(null);
        _rigidbody= this.GetComponent<Rigidbody>();
        _rigidbody.AddRelativeForce(Vector3.forward * _launchForceMultiplier * _rigidbody.mass * 10f);
        
    }
    private void OnCollisionEnter(Collision other) {

    }
    protected void DestroyProjectile() {
        Destroy(gameObject);
    }

    // Start is called before the first frame update
    protected virtual void Start(){
        Initialize(); 
    }

    // Update is called once per frame
    protected void Update(){
        _elapsedSeconds += Time.deltaTime;
        if(_elapsedSeconds >= _lifetimeSeconds){
            DestroyProjectile();
        }
    }


}
