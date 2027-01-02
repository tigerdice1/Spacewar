using UnityEngine;

public class CameraController : MonoBehaviour {
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform _followTarget;
    [SerializeField] private Vector3 _offset = new Vector3(0f, 15f, 0f);
    [SerializeField, Min(0f)] private float _followSpeed = 8f;
    private bool _isFollowing = true;
    private bool _ownsCamera;

    public Camera Camera => _camera;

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

    public void SetLocalCameraActive(bool active) {
        if (_camera) _camera.enabled = active;
    }

    public void SetFollowTarget(Transform target) {
        _followTarget = target;
    }

    public void SetFollowEnabled(bool isFollowing) {
        _isFollowing = isFollowing;
    }

    public void SnapToTarget() {
        if (_camera && _followTarget) _camera.transform.position = _followTarget.position + _offset;
    }

    private void LateUpdate() {
        if (!_isFollowing || !_followTarget || !_camera || !_camera.enabled) return;
        Vector3 targetPosition = _followTarget.position + _offset;
        _camera.transform.position = Vector3.Lerp(_camera.transform.position, targetPosition, Time.deltaTime * _followSpeed);
    }

    private void OnDestroy() {
        if (_ownsCamera && _camera) Destroy(_camera.gameObject);
    }
}
