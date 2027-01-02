using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(PlayerInputHandler), typeof(CameraController))]
public class PlayerController : MonoBehaviour {
    public int TeamID;

    [FormerlySerializedAs("_controlObject")]
    [SerializeField] private GameObject _controlTarget;

    private PlayerInputHandler _inputHandler;
    private CameraController _cameraController;
    private PlayerBase _ownedPlayer;
    private ControlPanel _activePanel;
    private PowerGenerator _openGenerator;
    private bool _initialized;
    private bool _subscribed;
    private bool _ready;
    private IMovable _movable;
    private IAimable _aimable;
    private IPrimaryActions _primaryActions;
    private bool _primaryHeld;

    // One entry per collider pair. Several pairs may share the same other collider.
    private readonly List<Collider> _contacts = new List<Collider>();

    public GameObject CurrentInteractable { get; private set; }
    public PickableItem NearbyItem { get; private set; }
    public GameObject ControlTarget => _controlTarget;
    public ControlPanel ActivePanel => _activePanel;

    public int SelectedSlotIndex { get; private set; }
    public event System.Action<int> SelectedItemUseRequested;

    public GameObject OwnedPlayer {
        get => _ownedPlayer ? _ownedPlayer.gameObject : null;
        set => BindOwnedPlayer(value ? value.GetComponent<PlayerBase>() : null);
    }

    private void Awake() {
        _inputHandler = GetComponent<PlayerInputHandler>();
        _cameraController = GetComponent<CameraController>();
        _inputHandler.enabled = false;
    }

    private void Start() {
        _initialized = true;
        if (!_ownedPlayer && _controlTarget) _ownedPlayer = _controlTarget.GetComponent<PlayerBase>();
        RefreshLocalControl();
    }

    private void BindOwnedPlayer(PlayerBase player) {
        if (ReferenceEquals(_ownedPlayer, player)) return;
        if (_initialized) StopLocalControl();
        _ownedPlayer = player;
        if (_initialized) RefreshLocalControl();
    }

    private void OnEnable() {
        if (_initialized) RefreshLocalControl();
    }

    private void OnDisable() {
        if (_initialized) StopLocalControl();
    }

    private void RefreshLocalControl() {
        if (!isActiveAndEnabled || !_ownedPlayer || !_ownedPlayer.isActiveAndEnabled || _ready) return;
        _ready = true;
        SetControlTarget(OwnedPlayer);
        _cameraController.Initialize();
        _inputHandler.enabled = true;
        SubscribeEvents();
    }

    private void StopLocalControl() {
        UnsubscribeEvents();
        _ready = false;
        if (_inputHandler) _inputHandler.enabled = false;
        CloseConsoleUI();
        LeavePanel();
        SetControlTarget(null);
        if (_cameraController) _cameraController.SetLocalCameraActive(false);
        _contacts.Clear();
        CurrentInteractable = null;
        NearbyItem = null;
    }

    private void SubscribeEvents() {
        if (_subscribed) return;
        _ownedPlayer.OnObjectEnteredTrigger += HandleTriggerEnter;
        _ownedPlayer.OnObjectExitedTrigger += HandleTriggerExit;
        _inputHandler.InteractionRequested += Interact;
        _inputHandler.SlotSelected += SelectInventorySlot;
        _inputHandler.UseSelectedItemRequested += UseSelectedItem;
        _inputHandler.CloseUIRequested += CloseConsoleUI;
        _inputHandler.PrimaryActionStarted += BeginPrimaryAction;
        _inputHandler.PrimaryActionEnded += EndPrimaryAction;
        _subscribed = true;
    }

    private void UnsubscribeEvents() {
        if (!_subscribed) return;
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
        _subscribed = false;
    }

    private void SelectInventorySlot(int index) {
        SelectedSlotIndex = index;
    }

    private void UseSelectedItem() {
        SelectedItemUseRequested?.Invoke(SelectedSlotIndex);
    }

    private void HandleTriggerEnter(Collider other) {
        if (!other) return;
        if (!other.GetComponentInParent<RepairableObject>() && !other.GetComponentInParent<PickableItem>()) return;
        _contacts.Add(other);
        RefreshContacts();
    }

    private void HandleTriggerExit(Collider other) {
        if (_contacts.Remove(other)) RefreshContacts();
    }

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

    private void Interact() {
        if (!_ready) return;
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

    private void CloseConsoleUI() {
        if (_openGenerator) _openGenerator.SetPanelVisible(false);
        _openGenerator = null;
    }

    public void LeavePanel() {
        EndPrimaryAction();
        ControlPanel panel = _activePanel;
        _activePanel = null;
        if (panel) {
            panel.Released -= LeavePanel;
            panel.Release(_ownedPlayer);
        }
        if (_ready) SetControlTarget(OwnedPlayer);
    }

    private void SetControlTarget(GameObject target) {
        EndPrimaryAction();
        if (_controlTarget && target != _controlTarget) _movable?.Move(Vector2.zero);
        _controlTarget = target;
        _movable = target ? target.GetComponent<IMovable>() : null;
        _aimable = target ? target.GetComponent<IAimable>() : null;
        _primaryActions = target ? target.GetComponent<IPrimaryActions>() : null;
        if (_cameraController) _cameraController.SetFollowTarget(target ? target.transform : null);
    }

    private bool CanSendInput() {
        return _ready && _ownedPlayer && _ownedPlayer.isActiveAndEnabled && _controlTarget && !_openGenerator
            && (_controlTarget == OwnedPlayer || (_activePanel && _activePanel.IsHeldBy(_ownedPlayer)));
    }

    private void BeginPrimaryAction() {
        if (!CanSendInput() || _primaryHeld || _primaryActions == null) return;
        _primaryHeld = true;
        _primaryActions.BeginPrimaryAction();
    }

    private void EndPrimaryAction() {
        if (_primaryHeld && _controlTarget) _primaryActions?.EndPrimaryAction();
        _primaryHeld = false;
    }

    public bool TryGetCursorHit(out RaycastHit hit) {
        hit = default;
        if (!_ready || !_cameraController || !_cameraController.Camera) return false;
        Ray ray = _cameraController.Camera.ScreenPointToRay(_inputHandler.MousePosition);
        return Physics.Raycast(ray, out hit, Mathf.Infinity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    private void Update() {
        if (!_initialized) return;
        if (!_ownedPlayer || !_ownedPlayer.isActiveAndEnabled) {
            if (_ready) StopLocalControl();
            return;
        }
        if (!_ready) RefreshLocalControl();
        if (_contacts.Count > 0) RefreshContacts();
        if (!ReferenceEquals(_activePanel, null) && (!_activePanel || !_activePanel.IsHeldBy(_ownedPlayer))) {
            LeavePanel();
        }
    }

    private void FixedUpdate() {
        if (!CanSendInput()) return;
        _movable?.Move(_inputHandler.MovementInput);
        if (_aimable != null && TryGetCursorHit(out RaycastHit hit)) _aimable.Look(hit.point);
    }
}
