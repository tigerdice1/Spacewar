using System.Collections.Generic;
using UnityEngine;

public class ControlPanel : RepairableObject {
    // Multiple consoles can point to the same device. Only the panel that
    // acquired the device may release it.
    private static readonly Dictionary<GameObject, ControlPanel> OccupiedDevices =
        new Dictionary<GameObject, ControlPanel>();

    private Electricity _electricity;
    private PlayerBase _operator;
    private GameObject _heldDevice;

    public event System.Action Released;
    public GameObject ControlTarget => _objectToControl;
    public bool IsOccupied => _objectToControl && OccupiedDevices.ContainsKey(_objectToControl);

    private bool CanOperate => isActiveAndEnabled && _isInteractive && _durability > 0f
        && _objectToControl && _objectToControl.activeInHierarchy
        && _electricity && _electricity.IsPowered && _electricity.State != CustomTypes.ElectricState.OFF;

    private void Start() {
        Initialize();
    }

    protected override void Initialize() {
        base.Initialize();
        _electricity = GetComponent<Electricity>();
        if (!_objectToControl || !_electricity) {
            Debug.LogError("ControlPanel requires Electricity and a control target.", this);
        }
    }

    public bool TryAcquire(PlayerBase player) {
        if (!player || !player.isActiveAndEnabled || !CanOperate || IsOccupied
            || !ReferenceEquals(_heldDevice, null)) return false;

        _operator = player;
        _heldDevice = _objectToControl;
        OccupiedDevices.Add(_heldDevice, this);
        return true;
    }

    public bool IsHeldBy(PlayerBase player) {
        return player && player.isActiveAndEnabled && _operator == player
            && CanOperate && _heldDevice == _objectToControl;
    }

    public bool Release(PlayerBase player) {
        if (ReferenceEquals(_operator, null) || !ReferenceEquals(_operator, player)) return false;
        ClearOccupant();
        return true;
    }

    private void ClearOccupant() {
        if (ReferenceEquals(_heldDevice, null)) return;
        // Destroyed Unity objects can still be dictionary keys.
        if (OccupiedDevices.TryGetValue(_heldDevice, out ControlPanel panel) && panel == this) {
            OccupiedDevices.Remove(_heldDevice);
        }
        _heldDevice = null;
        _operator = null;
        // Stop the previous input immediately, even during a same-frame handoff.
        Released?.Invoke();
    }

    protected override void Update() {
        base.Update();
        if (!ReferenceEquals(_heldDevice, null) && !IsHeldBy(_operator)) ClearOccupant();
    }

    private void OnDisable() {
        ClearOccupant();
    }
}
