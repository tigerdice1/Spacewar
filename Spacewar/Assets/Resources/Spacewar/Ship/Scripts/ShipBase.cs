using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipBase : MonoBehaviour, IMovable, IAimable, IPrimaryActions
{
    [Range(0, 100)]
    public float Throttle;
    public float Acceleration;
    public float MaxVelocity;
    public float ShipRotationSpeed;
    public float RotationSpeed => ShipRotationSpeed;
    public float ShipMaxHP;
    public float ShipHP;

    protected Rigidbody _rigidbody;

    [SerializeField]
    protected List<MissileRoom> _missileRooms;

    [SerializeField]
    protected List<MissileRoom> _loadedMissileRooms;
    [Tooltip("")]

    protected GameObject _targetObject;

    protected float _currentAngularSpeed;
    protected Quaternion _previousRotation;
    protected Vector3 _axis = Vector3.zero;

    protected float _angle = 0.0f;

    public float GetAngularSpeed{
        get => _currentAngularSpeed;
    }

    public List<MissileRoom> GetLoadedMissileRooms(){
        return _loadedMissileRooms;
    }

    public GameObject TargetObject{
        set => _targetObject = value;
        get => _targetObject;
    }

    protected void RefreshLoadedMissileRooms(){
        if(_missileRooms.Count == 0){
            return;
        }
        for(int i = 0; i < _missileRooms.Count; i++){
            if(_missileRooms[i] && !_loadedMissileRooms.Contains(_missileRooms[i])){
                _loadedMissileRooms.Add(_missileRooms[i]);
            }
            if(!_missileRooms[i].IsMissileLoaded && _loadedMissileRooms.Contains(_missileRooms[i])){
                _loadedMissileRooms.Remove(_missileRooms[i]);
            }
        } 
    }
    protected void UpdateAngularSpeed(){
        Quaternion currentRotation = transform.rotation;
        Quaternion deltaRotation = currentRotation * Quaternion.Inverse(_previousRotation);

        deltaRotation.ToAngleAxis(out _angle, out _axis);
        _currentAngularSpeed = _angle / Time.deltaTime;
        _previousRotation = transform.rotation;
    }

    public void Move(Vector2 movementInput){
        Vector3 direction = new Vector3(
        movementInput.x,
        0f,
        movementInput.y
        );
    }

    public void Look(Vector3 targetPosition){
        
    }

    public void HandleLeftMouseClick(PlayerController controller){
        var missileRooms = GetLoadedMissileRooms();
        foreach (var room in missileRooms){
            room.LaunchMissile();
        }
    }

    public void BeginPrimaryAction(){

    }

    public void EndPrimaryAction(){

    }

    public void UpdateAnimation(PlayerController controller){
        // 필요 시 구현
    }

    protected void Awake(){
        _rigidbody = GetComponent<Rigidbody>();
    }

    protected virtual void Initialize(){
        _previousRotation = transform.rotation;
    }
    // Start is called before the first frame update
    protected virtual void Start(){
        
    }

    // Update is called once per frame
    protected virtual void Update(){
        
    }
}
