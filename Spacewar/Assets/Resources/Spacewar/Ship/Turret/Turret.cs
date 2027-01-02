using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Turret : MonoBehaviour, IAimable, IPrimaryActions
{
    public float TurretRotationSpeed;
    [SerializeField]
    private ShipBase _ownerShip;
    [SerializeField]
    private float _rpm;
    [SerializeField]
    private GameObject _bulletPrefab;
    [SerializeField]    
    [FormerlySerializedAs("_bulletSpawnPoints")]
    private List<Transform> _muzzlePoints = new List<Transform>();
    private int _nextMuzzleIndex = 0;
    private bool _isFiring = false;
    private float _fireElapsedSeconds = 0f;
    private float _secondsPerShot;
    
    public float RotationSpeed => TurretRotationSpeed;
    
    public List<Transform> BulletSpawnPoints{
        get => _muzzlePoints;
        set => _muzzlePoints = value;
    }

    public bool IsFiring => _isFiring;

    private void Awake() {
        _secondsPerShot = _rpm > 0f ? 60f / _rpm : float.PositiveInfinity;
    }

    public void Look(Vector3 targetPosition) {
        Vector3 direction = Vector3.ProjectOnPlane(targetPosition - transform.position, transform.up);
        if (direction.sqrMagnitude < 0.0001f) return;
        Quaternion target = Quaternion.LookRotation(direction, transform.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Mathf.Clamp01(TurretRotationSpeed));
    }

    public void BeginPrimaryAction() {
        _isFiring = isActiveAndEnabled;
    }

    public void EndPrimaryAction() {
        _isFiring = false;
    }

    private void OnDisable() {
        EndPrimaryAction();
    }

    private void LateUpdate() {
        if (!_isFiring || _muzzlePoints == null || _muzzlePoints.Count == 0) return;
        _fireElapsedSeconds += Time.deltaTime;
        if (_fireElapsedSeconds < _secondsPerShot) return;
        _fireElapsedSeconds = 0f;
        _nextMuzzleIndex %= _muzzlePoints.Count;
        Transform muzzle = _muzzlePoints[_nextMuzzleIndex++];
        if (!muzzle) return;

        if (!_bulletPrefab) return;
        GameObject bullet = Instantiate(_bulletPrefab, muzzle.position, muzzle.rotation);
        if (bullet && bullet.TryGetComponent(out Projectile projectile)) projectile.OwnerShip = _ownerShip;
    }
}
