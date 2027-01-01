using UnityEngine;

public class CameraController : MonoBehaviour
{
    /* Essential Variables */
    // Specifies the main camera. If not, you may not be able to see the time point properly.
    #region Private Variables

    [SerializeField]
    [Tooltip("카메라")]
    private Camera _camera;

    /* Optional Variables */
    [SerializeField]
    [Tooltip("따라갈 물체")]
    private Transform _followTarget;

    [field: SerializeField]
    [Tooltip("카메라와 따라갈 물체 사이의 거리")]
    private Vector3 _offset;
    private float _followSpeed = 8.0f;

	[Tooltip("카메라가 해당 물체를 따라가게 할지 선택합니다")]
    private bool _isFollowing = true;

    #endregion Private Variables

    #region Public Properties

    public Camera Camera => _camera;

    #endregion Public Properties

    #region Public Methods

        // Change the target to follow
    public void SetFollowTarget(Transform target){
        _followTarget = target;
    }
        // Select whether the camera tracks the target.
    public void SetFollowEnabled(bool isFollowing){
        _isFollowing = isFollowing;
    }
    
    // Move the location of the camera to the target location.
    public void SnapToTarget(){
        if(_followTarget != null){
            Vector3 targetPosition = _followTarget.position + _offset;
            _camera.transform.position = targetPosition;
        }
    }

    #endregion Public Methods
    
    #region Private Methods
    public void Initialize(){
        if(!_camera){
            GameObject cameraObject = new GameObject("PlayerCamera");
            _camera = cameraObject.AddComponent<Camera>();
            cameraObject.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);
        }
        
        SnapToTarget();
    }

    private void SmoothFollowTarget(){
        if(!_isFollowing || !_followTarget || !_camera)
            return;
            
        Vector3 targetPosition = 
        _followTarget.position + _offset;
        float t =   Time.deltaTime * _followSpeed;
        _camera.transform.position = Vector3.Lerp(_camera.transform.position, targetPosition, t);
        
    }
    
    #endregion Private Methods

    void LateUpdate(){
        SmoothFollowTarget();
        
    }
}
