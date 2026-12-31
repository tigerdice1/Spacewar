using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class Turret : MonoBehaviour, IControllable
{
    public float TurretRotationSpeed;
    [SerializeField]
    private ShipBase _ownerShip;
    [SerializeField]
    private float _rpm;
    [SerializeField]
    private GameObject _bulletPrefab;
    [SerializeField]    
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

        public bool IsFiring{
        get => _isFiring;
        set => _isFiring = value;
    }

    void Initialize(){
        // RPM을 기반으로 초당 발사 간격 계산
        _secondsPerShot = 60f / _rpm;
    }

        void Awake(){
        Initialize();
    }

    void OnDebugMode(){

    }

    public void Move(PlayerController controller){
        // Turret Wont move.
    }

    public void Look(PlayerController controller, float rotationInterpolationRate, bool useSlerp){
        controller.LookAtCursor(rotationInterpolationRate, false);
    }

    public void HandleLeftMouseClick(PlayerController controller){
        IsFiring = true;
    }

    public void UpdateAnimation(PlayerController controller){
        // 필요 시 구현
    }

    private void UpdateFiring(){
        _fireElapsedSeconds += Time.deltaTime;
        if (_fireElapsedSeconds >= _secondsPerShot)
        {
            if (_muzzlePoints.Count == 0)
            {
                Debug.LogWarning("Bullet Spawn Points are not assigned.");
                return;
            }

            // 순환하여 발사 위치 선택
            _nextMuzzleIndex %= _muzzlePoints.Count;
            Transform spawnPoint = _muzzlePoints[_nextMuzzleIndex];
            GameObject bulletInstance;
             // 탄환 인스턴스 생성
            bulletInstance = PhotonNetwork.Instantiate(PrefabPath.BulletPrefabPath, spawnPoint.position, spawnPoint.rotation);
            

            // 탄환의 OwnerShip 설정
            Projectile projectile = bulletInstance.GetComponent<Projectile>();
            if (projectile != null){
                projectile.OwnerShip = _ownerShip;
            }

            _fireElapsedSeconds = 0f;
            _nextMuzzleIndex++;
        }
    }

    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {
        if(_isFiring){
            UpdateFiring();
        }
    }
}
