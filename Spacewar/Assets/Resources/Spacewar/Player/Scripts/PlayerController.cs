using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// 승무원의 로컬 입력을 현재 조종 대상에 전달하고 콘솔 점유와 카메라 전환을 묶어 관리한다.
// 입력 처리기와 카메라 제어기는 이 컨트롤러와 같은 게임 오브젝트에 있어야 한다.
[RequireComponent(typeof(PlayerInputHandler), typeof(CameraController))]
public class PlayerController : MonoBehaviour {
    public int TeamID;

    [FormerlySerializedAs("_controlObject")]
    [SerializeField] private GameObject _controlTarget;

    private PlayerInputHandler _inputHandler;
    private CameraController _cameraController;
    // 내 승무원은 장비를 조종하는 동안에도 유지된다. _controlTarget은 입력을 받을 대상이다.
    private PlayerBase _ownedPlayer;
    private ControlPanel _activePanel;
    private PowerGenerator _openGenerator;
    private bool _isInitialized;
    private bool _hasEventSubscriptions;
    private bool _isLocalControlActive;
    // 대상을 바꿀 때 해당 오브젝트가 구현한 기능을 캐시한다. 지원하지 않는 기능은 null이다.
    private IMovable _movable;
    private IAimable _aimable;
    private IPrimaryActions _primaryActions;
    private bool _isPrimaryActionActive;

    // 콜라이더 쌍마다 접촉 하나를 기록한다. 서로 다른 쌍이 같은 상대 콜라이더를 공유할 수 있다.
    private readonly List<Collider> _contacts = new List<Collider>();

    // 승무원의 접촉 목록에서 고른 가까운 설비와 아이템이다. NearbyItem 탐지만으로 줍기는 실행되지 않는다.
    public GameObject CurrentInteractable { get; private set; }
    public PickableItem NearbyItem { get; private set; }
    public GameObject ControlTarget => _controlTarget;
    public ControlPanel ActivePanel => _activePanel;

    // 0부터 시작하는 인벤토리 슬롯 인덱스와 F키 사용 요청이다. 현재 SelectedItemUseRequested의 실제 사용 처리 구독자는 없다.
    public int SelectedSlotIndex { get; private set; }
    public event System.Action<int> SelectedItemUseRequested;

    // GameManager가 생성한 승무원을 연결하는 진입점이다. 실제 저장 대상은 해당 모델의 PlayerBase이다.
    public GameObject OwnedPlayer {
        get => _ownedPlayer ? _ownedPlayer.gameObject : null;
        set => BindOwnedPlayer(value ? value.GetComponent<PlayerBase>() : null);
    }

    // 필수 컴포넌트를 확보하고 승무원 연결이 끝날 때까지 입력을 비활성화한다.
    private void Awake() {
        _inputHandler = GetComponent<PlayerInputHandler>();
        _cameraController = GetComponent<CameraController>();
        _inputHandler.enabled = false;
    }

    // 스폰 직후 연결된 승무원 또는 기존 직렬화 대상을 바탕으로 조종을 시작한다.
    private void Start() {
        _isInitialized = true;
        if (!_ownedPlayer && _controlTarget) _ownedPlayer = _controlTarget.GetComponent<PlayerBase>();
        RefreshLocalControl();
    }

    // 승무원 교체 시 이전 입력 구독과 점유를 정리하고 새 승무원에 조종을 다시 연결한다.
    private void BindOwnedPlayer(PlayerBase player) {
        if (ReferenceEquals(_ownedPlayer, player)) return;
        if (_isInitialized) StopLocalControl();
        _ownedPlayer = player;
        if (_isInitialized) RefreshLocalControl();
    }

    // 이미 초기화된 컨트롤러가 다시 활성화되면 조종을 복구한다.
    private void OnEnable() {
        if (_isInitialized) RefreshLocalControl();
    }

    // 비활성화 시 입력·이벤트·설비 점유가 남지 않도록 정리한다.
    private void OnDisable() {
        if (_isInitialized) StopLocalControl();
    }

    // 활성 승무원이 준비된 경우에만 카메라와 입력을 켜고 이벤트를 한 번 구독한다.
    private void RefreshLocalControl() {
        if (!isActiveAndEnabled || !_ownedPlayer || !_ownedPlayer.isActiveAndEnabled || _isLocalControlActive) return;
        _isLocalControlActive = true;
        SetControlTarget(OwnedPlayer);
        _cameraController.Initialize();
        _inputHandler.enabled = true;
        SubscribeEvents();
    }

    // 승무원 손실 또는 컨트롤러 비활성화 시 UI, 동작, 점유, 추적, 접촉 상태를 해제한다.
    private void StopLocalControl() {
        UnsubscribeEvents();
        _isLocalControlActive = false;
        if (_inputHandler) _inputHandler.enabled = false;
        CloseConsoleUI();
        LeavePanel();
        SetControlTarget(null);
        if (_cameraController) _cameraController.SetLocalCameraActive(false);
        _contacts.Clear();
        CurrentInteractable = null;
        NearbyItem = null;
    }

    // 승무원 트리거와 입력 의도를 동작에 연결한다. I키·G키 이벤트는 현재 여기서 구독하지 않는다.
    private void SubscribeEvents() {
        if (_hasEventSubscriptions) return;
        _ownedPlayer.OnObjectEnteredTrigger += HandleTriggerEnter;
        _ownedPlayer.OnObjectExitedTrigger += HandleTriggerExit;
        _inputHandler.InteractionRequested += Interact;
        _inputHandler.SlotSelected += SelectInventorySlot;
        _inputHandler.UseSelectedItemRequested += UseSelectedItem;
        _inputHandler.CloseUIRequested += CloseConsoleUI;
        _inputHandler.PrimaryActionStarted += BeginPrimaryAction;
        _inputHandler.PrimaryActionEnded += EndPrimaryAction;
        _hasEventSubscriptions = true;
    }

    // 연결했던 같은 이벤트 처리기를 제거하여 재활성화 때 중복 호출되지 않게 한다.
    private void UnsubscribeEvents() {
        if (!_hasEventSubscriptions) return;
        if (_ownedPlayer) {
            _ownedPlayer.OnObjectEnteredTrigger -= HandleTriggerEnter;
            _ownedPlayer.OnObjectExitedTrigger -= HandleTriggerExit;
        }
        if (_inputHandler) {
            _inputHandler.InteractionRequested -= Interact;
            _inputHandler.SlotSelected -= SelectInventorySlot;
            _inputHandler.UseSelectedItemRequested -= UseSelectedItem;
            _inputHandler.CloseUIRequested -= CloseConsoleUI;
            _inputHandler.PrimaryActionStarted -= BeginPrimaryAction;
            _inputHandler.PrimaryActionEnded -= EndPrimaryAction;
        }
        _hasEventSubscriptions = false;
    }

    // 입력 처리기가 변환한 실제 슬롯 인덱스를 저장한다. 현재 UI_Player.MoveInventoryPicker 호출은 연결되어 있지 않다.
    private void SelectInventorySlot(int slotIndex) {
        SelectedSlotIndex = slotIndex;
    }

    // 선택된 슬롯의 사용 의도를 외부에 알린다. 장착·소모 처리는 구독자가 맡아야 한다.
    private void UseSelectedItem() {
        SelectedItemUseRequested?.Invoke(SelectedSlotIndex);
    }

    // 설비나 아이템에 속한 콜라이더만 상호작용 접촉으로 기록한다.
    private void HandleTriggerEnter(Collider other) {
        if (!other) return;
        if (!other.GetComponentInParent<RepairableObject>() && !other.GetComponentInParent<PickableItem>()) return;
        _contacts.Add(other);
        RefreshContacts();
    }

    // 한 접촉이 끝나면 남은 접촉을 다시 확인한다. 다른 콜라이더 접촉이 남아 있으면 범위가 유지된다.
    private void HandleTriggerExit(Collider other) {
        if (_contacts.Remove(other)) RefreshContacts();
    }

    // 유효한 접촉에서 상호작용 대상을 고르고, 조종 중인 패널이나 열린 발전기에서 벗어나면 해제한다.
    private void RefreshContacts() {
        CurrentInteractable = null;
        NearbyItem = null;
        bool inPanelRange = false;
        bool inGeneratorRange = false;
        for (int i = _contacts.Count - 1; i >= 0; --i) {
            Collider other = _contacts[i];
            if (!other || !other.enabled || !other.gameObject.activeInHierarchy) {
                _contacts.RemoveAt(i);
                continue;
            }
            RepairableObject device = other.GetComponentInParent<RepairableObject>();
            if (device && device.isActiveAndEnabled) {
                if (!CurrentInteractable) CurrentInteractable = device.gameObject;
                if (device == _activePanel) inPanelRange = true;
                if (device == _openGenerator) inGeneratorRange = true;
            }
            PickableItem item = other.GetComponentInParent<PickableItem>();
            if (item && !item.IsAttached && !NearbyItem) NearbyItem = item;
        }
        if (!inPanelRange && _activePanel) LeavePanel();
        if (!inGeneratorRange && _openGenerator) CloseConsoleUI();
    }

    // E키는 현재 사용을 끝내거나 새 설비를 사용한다. 패널 점유 성공 후에만 조종 대상을 전환한다.
    private void Interact() {
        if (!_isLocalControlActive) return;
        if (_activePanel) {
            LeavePanel();
            return;
        }
        if (_openGenerator) {
            CloseConsoleUI();
            return;
        }
        if (!CurrentInteractable) return;
        if (CurrentInteractable.TryGetComponent(out ControlPanel panel)) {
            if (panel.TryAcquire(_ownedPlayer)) {
                _activePanel = panel;
                panel.Released += LeavePanel;
                SetControlTarget(panel.ControlTarget);
            }
        } else if (CurrentInteractable.TryGetComponent(out PowerGenerator generator)
            && generator.SetPanelVisible(true)) {
            EndPrimaryAction();
            if (_controlTarget) _movable?.Move(Vector2.zero);
            _openGenerator = generator;
        }
    }

    // 열어 둔 발전기 창을 닫는다. 창이 열린 동안 막혔던 이동·주 동작 입력이 다시 허용된다.
    private void CloseConsoleUI() {
        if (_openGenerator) _openGenerator.SetPanelVisible(false);
        _openGenerator = null;
    }

    // 사격 등 주 동작을 먼저 멈추고 점유를 반납한 뒤 입력과 카메라를 승무원에게 되돌린다.
    public void LeavePanel() {
        EndPrimaryAction();
        ControlPanel panel = _activePanel;
        _activePanel = null;
        if (panel) {
            panel.Released -= LeavePanel;
            panel.Release(_ownedPlayer);
        }
        if (_isLocalControlActive) SetControlTarget(OwnedPlayer);
    }

    // 기존 대상의 동작과 이동을 멈춘 뒤 새 대상의 이동·조준·주 동작 인터페이스와 카메라 추적을 연결한다.
    private void SetControlTarget(GameObject target) {
        EndPrimaryAction();
        if (_controlTarget && target != _controlTarget) _movable?.Move(Vector2.zero);
        _controlTarget = target;
        _movable = target ? target.GetComponent<IMovable>() : null;
        _aimable = target ? target.GetComponent<IAimable>() : null;
        _primaryActions = target ? target.GetComponent<IPrimaryActions>() : null;
        if (_cameraController) _cameraController.SetFollowTarget(target ? target.transform : null);
    }

    // 승무원이 활성이고 발전기 창이 닫혀 있으며, 장비라면 점유가 유지될 때만 입력을 전달한다.
    private bool CanSendInput() {
        return _isLocalControlActive && _ownedPlayer && _ownedPlayer.isActiveAndEnabled && _controlTarget && !_openGenerator
            && (_controlTarget == OwnedPlayer || (_activePanel && _activePanel.IsHeldBy(_ownedPlayer)));
    }

    // 좌클릭 시작을 현재 대상에 한 번 전달한다. 누른 상태를 기록해 중복 시작을 막는다.
    private void BeginPrimaryAction() {
        if (!CanSendInput() || _isPrimaryActionActive || _primaryActions == null) return;
        _isPrimaryActionActive = true;
        _primaryActions.BeginPrimaryAction();
    }

    // 진행 중인 주 동작을 종료한다. 조종 전환·점유 해제 때도 이 경로로 연사를 멈춘다.
    private void EndPrimaryAction() {
        if (_isPrimaryActionActive && _controlTarget) _primaryActions?.EndPrimaryAction();
        _isPrimaryActionActive = false;
    }

    // 이 컨트롤러의 카메라에서 커서 방향으로 광선을 쏴 조준 지점을 구한다. 트리거는 제외한다.
    public bool TryGetCursorHit(out RaycastHit hit) {
        hit = default;
        if (!_isLocalControlActive || !_cameraController || !_cameraController.Camera) return false;
        Ray ray = _cameraController.Camera.ScreenPointToRay(_inputHandler.MousePosition);
        return Physics.Raycast(ray, out hit, Mathf.Infinity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    // 승무원과 접촉·점유의 유효성을 매 프레임 확인하여 외부 비활성화나 강제 해제를 반영한다.
    private void Update() {
        if (!_isInitialized) return;
        if (!_ownedPlayer || !_ownedPlayer.isActiveAndEnabled) {
            if (_isLocalControlActive) StopLocalControl();
            return;
        }
        if (!_isLocalControlActive) RefreshLocalControl();
        if (_contacts.Count > 0) RefreshContacts();
        if (!ReferenceEquals(_activePanel, null) && (!_activePanel || !_activePanel.IsHeldBy(_ownedPlayer))) {
            LeavePanel();
        }
    }

    // 물리 갱신 주기에 맞춰 이동 입력과 광선이 맞은 조준 지점을 현재 대상에 전달한다.
    private void FixedUpdate() {
        if (!CanSendInput()) return;
        _movable?.Move(_inputHandler.MovementInput);
        if (_aimable != null && TryGetCursorHit(out RaycastHit hit)) _aimable.Look(hit.point);
    }
}
