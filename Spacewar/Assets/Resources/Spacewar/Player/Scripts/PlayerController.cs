using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Realtime;
using Photon.Pun;

public class PlayerController : MonoBehaviourPunCallbacks
{ 
    #region Public Variables
    public bool IsMine;
    public bool IsTeam1;
    [Tooltip("플레이어가 접촉한 오브젝트")]
    public GameObject TriggerObject;
    public PickableItem TriggerItem;
    
    #endregion Public Variables

    #region Private Variables
    private PlayerInputHandler _inputHandler;
    private UIManager _uiManager;
    [SerializeField]
    [Tooltip("플레이어가 컨트롤 할 오브젝트")]
    private GameObject _controlObject; // 현재 컨트롤 중인 오브젝트. 
    private PlayerBase _defaultPlayer; // 자신이 담당하고 있는 캐릭터의 컴포넌트 
    private Rigidbody _controlledRigidbody;
    private int _inventoryIndex = 0;
    private CameraController _cameraController;

    private bool _isSubscribedToPlayerEvents;
    #endregion Private Variables
    
    #region Properties

    public GameObject DefaultPlayer{
        get => _defaultPlayer != null
        ? _defaultPlayer.gameObject
        : null;

        set{
            _defaultPlayer = value != null
            ? value.GetComponent<PlayerBase>()
            : null;
        }
    }
    public GameObject ControlObject{
        set{
            _controlObject = value;
            _controlledRigidbody = _controlObject.GetComponent<Rigidbody>();
        }
        get => _controlObject; 
    }

    #endregion Properties

    #region Public Methods
    public RaycastHit GetCursorRaycastResult(){
        Ray ray = _cameraController.Camera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitResult;
        if(!Physics.Raycast(ray, out hitResult)){
            
        }
        return hitResult;
    }
    public void LookAtCursor(float maxRotationSpeed, bool useSlerp){
        var hitResult = GetCursorRaycastResult();
        Vector3 direction = new Vector3(hitResult.point.x, _controlObject.transform.position.y, hitResult.point.z) - _controlObject.transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        _controlObject.transform.rotation = useSlerp ? Quaternion.Slerp(_controlObject.transform.rotation, lookRotation, maxRotationSpeed * Time.deltaTime) :
        Quaternion.Lerp(_controlObject.transform.rotation, lookRotation, maxRotationSpeed * Time.deltaTime);
    }


    #endregion Public Methods

    #region Private Methods
    private void Initialize(){
        IsMine = photonView.IsMine ||
            GameManager.Instance().IsDebugMode;
        
        _inputHandler.enabled = IsMine;
        ControlObject = _controlObject != null
            ? ControlObject : DefaultPlayer;

        _cameraController = GetComponent<CameraController>();

        if(DefaultPlayer != null){
            var player = DefaultPlayer.GetComponent<PlayerBase>();

            if(player != null){
                player.PlayerController = this;
                BindPlayer(player);
            }
        }
        if(GameManager.Instance().IsDebugMode){
            IsMine = true;
        }
    }

    public void HandleTriggerEnter(Collider other){
        Debug.Log("HandleTriggerEnter");
        var item = other.GetComponent<PickableItem>();
        // 들어간 트리거가 아이템일 때
        if(item != null && !item.IsAttached){
            TriggerItem = item;
            return;
        }
        
        var console = other.GetComponent<FixableObjects>();
        // 들어간 트리거가 엑세스 가능한 FixableObjects 일 때.
        if(console != null){
            TriggerObject = other.gameObject;
        }
    }

    public void HandleTriggerExit(Collider other){
        Debug.Log("HandleTriggerExit");
        var item = other.GetComponent<PickableItem>();
        // 나온 트리거가 아이템일 때
        if(item != null){
            TriggerItem = null;
            return;
        }

        var controlPanel = other.GetComponent<FixableObjects>();
        // 나온 트리거가 콘솔일 떄
        if(controlPanel != null){
            // 플레이어캐릭터 말고 다른 오브젝트를 조종중이었다면 오브젝트를 기본 컨트롤 오브젝트로 변경
            if(!_controlObject.CompareTag("Player")){
                _controlObject = DefaultPlayer;
            }
        }
        TriggerObject = null;
    }

    private void Interact(){

    }

    private void UseItem(){

    }

    private void SelectInventorySlot(int index){

    }
    private void SubscribePlayerEvents(){
        if(!IsMine ||
        _defaultPlayer == null ||
        _isSubscribedToPlayerEvents)
            return;

        _defaultPlayer.OnObjectEnteredTrigger += HandleTriggerEnter;
        _defaultPlayer.OnObjectExitedTrigger += HandleTriggerExit;

        _inputHandler.InteractionRequested += Interact;
        _inputHandler.UseItemRequested += UseItem;
        _inputHandler.SlotSelected += SelectInventorySlot;

        _isSubscribedToPlayerEvents = true;    
        
    }

    private void UnSubscribePlayerEvents(){
        if(!_isSubscribedToPlayerEvents)
            return;
        
        if(_defaultPlayer != null){
            _defaultPlayer.OnObjectEnteredTrigger -= HandleTriggerEnter;
            _defaultPlayer.OnObjectExitedTrigger -= HandleTriggerExit;

            _inputHandler.InteractionRequested -= Interact;
            _inputHandler.UseItemRequested -= UseItem;
            _inputHandler.SlotSelected -= SelectInventorySlot;
        }

        _isSubscribedToPlayerEvents = false;
    }

    private void BindPlayer(PlayerBase player){
        UnSubscribePlayerEvents();

        DefaultPlayer = player.gameObject;

        if(isActiveAndEnabled)
            SubscribePlayerEvents();
        
    }

   
    #endregion Private Methods

    public override void OnEnable(){
        base.OnEnable();
        
        SubscribePlayerEvents();
    }

    public override void OnDisable(){
        UnSubscribePlayerEvents();
        base.OnDisable();
    }

    private void Awake(){
        _inputHandler = GetComponent<PlayerInputHandler>();
    }
    // Start is called before the first frame update
    private void Start(){
        Initialize();

    }
    // Update is called once per frame
    void Update(){
        if(IsMine){
        }
    }

    void FixedUpdate(){
        if (IsMine){
        }
    }
}