using UnityEngine;

// 조종 대상의 Transform만 추적하는 로컬 카메라 담당이다. 입력이나 장비 점유는 처리하지 않는다.
public class CameraController : MonoBehaviour {
    // 카메라와 추적 대상은 런타임에 연결된다. 오프셋은 월드 좌표 기준이다.
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform _followTarget;
    [SerializeField] private Vector3 _offset = new Vector3(0f, 15f, 0f);
    [SerializeField, Min(0f)] private float _followSpeed = 8f;
    private bool _isFollowing = true;
    // 직접 생성한 카메라만 컨트롤러가 파괴될 때 함께 정리한다.
    private bool _ownsCamera;

    // 컨트롤러가 커서 광선을 계산할 때 사용하는 실제 카메라 참조이다.
    public Camera Camera => _camera;

    // 카메라가 없으면 위에서 내려다보는 PlayerCamera를 만들고 추적 위치로 즉시 이동한다.
    // 현재 생성 경로는 AudioListener와 MainCamera 태그를 추가하지 않는다.
    public void Initialize() {
        if (!_camera) {
            GameObject cameraObject = new GameObject("PlayerCamera");
            _camera = cameraObject.AddComponent<Camera>();
            cameraObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _ownsCamera = true;
        }
        SetLocalCameraActive(true);
        SnapToTarget();
    }

    // 로컬 시점의 렌더링만 켜거나 끈다. 카메라 오브젝트 자체를 파괴하지 않는다.
    public void SetLocalCameraActive(bool active) {
        if (_camera) _camera.enabled = active;
    }

    // 승무원·포탑·함선 등 새 조종 대상의 Transform을 받아 추적 대상을 바꾼다.
    public void SetFollowTarget(Transform target) {
        _followTarget = target;
    }

    // 카메라는 유지한 채 자동 추적 여부만 전환한다.
    public void SetFollowEnabled(bool isFollowing) {
        _isFollowing = isFollowing;
    }

    // 초기화 직후 보간을 기다리지 않고 대상 위치와 오프셋에 맞춘다.
    public void SnapToTarget() {
        if (_camera && _followTarget) _camera.transform.position = _followTarget.position + _offset;
    }

    // 대상의 이동 갱신 이후 카메라를 목표 위치로 부드럽게 이동한다.
    private void LateUpdate() {
        if (!_isFollowing || !_followTarget || !_camera || !_camera.enabled) return;
        Vector3 targetPosition = _followTarget.position + _offset;
        _camera.transform.position = Vector3.Lerp(_camera.transform.position, targetPosition, Time.deltaTime * _followSpeed);
    }

    // 이 컴포넌트가 만든 카메라가 씬에 남지 않도록 함께 제거한다.
    private void OnDestroy() {
        if (_ownsCamera && _camera) Destroy(_camera.gameObject);
    }
}
