using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// PlayerController가 조작하는 포탑. 조준·주 액션 인터페이스로 회전과 연속 발사를 수행한다.
public class Turret : MonoBehaviour, IAimable, IPrimaryActions
{
    [SerializeField]
    [FormerlySerializedAs("TurretRotationSpeed")]
    // 각속도가 아니라 한 번의 조준 갱신에서 적용할 Slerp 보간 비율이다.
    private float _rotationBlendFactor;
    [SerializeField]
    // 생성한 탄환에 전달할 소유 함선. 현재 이 참조만으로 아군 피해가 차단되지는 않는다.
    private ShipBase _ownerShip;
    [SerializeField]
    // 분당 발사 수. Awake에서 한 발 사이의 대기 시간으로 변환한다.
    private float _rpm;
    [SerializeField]
    // 발사할 때 생성하는 BULLET 프리팹. Bullet_120mm가 Projectile을 상속한다.
    private GameObject _bulletPrefab;
    [SerializeField]    
    [FormerlySerializedAs("_bulletSpawnPoints")]
    // 순서대로 번갈아 사용할 발사구. 기존 직렬화 이름도 유지해 프리팹 참조를 보존한다.
    private List<Transform> _muzzlePoints = new List<Transform>();
    private int _nextMuzzleIndex = 0;
    private bool _isFiring = false;
    private float _fireElapsedSeconds = 0f;
    private float _secondsPerShot;
    
    public float GetRotationBlendFactor => _rotationBlendFactor;
    
    // 외부에서 발사구 목록을 조회하거나 교체할 수 있는 접근자.
    public List<Transform> BulletSpawnPoints{
        get => _muzzlePoints;
        set => _muzzlePoints = value;
    }

    public bool IsFiring => _isFiring;

    // RPM을 초 단위 발사 간격으로 환산한다. RPM이 0 이하이면 발사 간격을 무한대로 둔다.
    private void Awake() {
        _secondsPerShot = _rpm > 0f ? 60f / _rpm : float.PositiveInfinity;
    }

    // 목표 방향을 포탑의 수평면에 투영하고 해당 방향으로 회전을 보간한다.
    public void Look(Vector3 targetPosition) {
        Vector3 direction = Vector3.ProjectOnPlane(targetPosition - transform.position, transform.up);
        if (direction.sqrMagnitude < 0.0001f) return;
        Quaternion target = Quaternion.LookRotation(direction, transform.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Mathf.Clamp01(_rotationBlendFactor));
    }

    // 활성 포탑에서 주 액션이 시작되면 연속 발사 상태로 전환한다.
    public void BeginPrimaryAction() {
        _isFiring = isActiveAndEnabled;
    }

    // 버튼 해제 또는 콘솔 제어권 반납 시 연속 발사를 중단한다.
    public void EndPrimaryAction() {
        _isFiring = false;
    }

    // 포탑이 비활성화되어도 발사 상태가 남지 않도록 종료한다.
    private void OnDisable() {
        EndPrimaryAction();
    }

    // 발사 간격이 지날 때 다음 발사구에서 탄환을 생성하고 소유 함선을 전달한다.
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
