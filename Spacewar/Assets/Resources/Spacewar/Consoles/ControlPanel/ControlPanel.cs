using System.Collections.Generic;
using UnityEngine;

// 수리 가능한 조작 콘솔. PlayerController의 요청으로 포탑·함선 제어권을 획득하거나 반납한다.
public class ControlPanel : RepairableObject {
    // 여러 콘솔이 한 장치를 가리킬 수 있으며, 실제 점유한 콘솔만 그 장치의 점유를 해제한다.
    private static readonly Dictionary<GameObject, ControlPanel> OccupiedDevices =
        new Dictionary<GameObject, ControlPanel>();

    // 같은 오브젝트의 전력 상태, 현재 조작자, 실제 점유한 장치를 기억한다.
    private Electricity _electricity;
    private PlayerBase _operator;
    private GameObject _heldDevice;

    // 점유 해제 즉시 PlayerController에 알려 이전 조작자의 발사와 입력을 중단한다.
    public event System.Action Released;
    public GameObject ControlTarget => _objectToControl;
    public bool IsOccupied => _objectToControl && OccupiedDevices.ContainsKey(_objectToControl);

    // 콘솔·대상이 활성화되고 내구도와 전력이 남아 있어야 사용할 수 있다.
    private bool CanOperate => isActiveAndEnabled && _isInteractive && _durability > 0f
        && _objectToControl && _objectToControl.activeInHierarchy
        && _electricity && _electricity.IsPowered && _electricity.State != CustomTypes.ElectricState.OFF;

    // 씬에 연결된 대상과 전력 컴포넌트를 시작 시 확인한다.
    private void Start() {
        Initialize();
    }

    // 부모 초기화 후 같은 오브젝트에서 Electricity를 찾는다.
    protected override void Initialize() {
        base.Initialize();
        _electricity = GetComponent<Electricity>();
        if (!_objectToControl || !_electricity) {
            Debug.LogError("ControlPanel requires Electricity and a control target.", this);
        }
    }

    // 활성 플레이어만 빈 장치를 점유한다. 같은 장치를 가리키는 다른 콘솔과도 중복 점유를 막는다.
    public bool TryAcquire(PlayerBase player) {
        if (!player || !player.isActiveAndEnabled || !CanOperate || IsOccupied
            || !ReferenceEquals(_heldDevice, null)) return false;

        _operator = player;
        _heldDevice = _objectToControl;
        OccupiedDevices.Add(_heldDevice, this);
        return true;
    }

    // 점유자뿐 아니라 전력·내구도·조작 대상의 변경 여부까지 현재 상태로 검사한다.
    public bool IsHeldBy(PlayerBase player) {
        return player && player.isActiveAndEnabled && _operator == player
            && CanOperate && _heldDevice == _objectToControl;
    }

    // 점유 중인 플레이어의 반납 요청만 수락한다.
    public bool Release(PlayerBase player) {
        if (ReferenceEquals(_operator, null) || !ReferenceEquals(_operator, player)) return false;
        ClearOccupant();
        return true;
    }

    // 점유 테이블과 참조를 비운 뒤 해제 이벤트를 보낸다. 반복 해제는 무시한다.
    private void ClearOccupant() {
        if (ReferenceEquals(_heldDevice, null)) return;
        // 파괴된 Unity 오브젝트도 딕셔너리 키로 남을 수 있으므로 저장한 참조로 제거한다.
        if (OccupiedDevices.TryGetValue(_heldDevice, out ControlPanel panel) && panel == this) {
            OccupiedDevices.Remove(_heldDevice);
        }
        _heldDevice = null;
        _operator = null;
        // 같은 프레임에 다른 플레이어가 장치를 넘겨받아도 이전 입력부터 즉시 종료한다.
        Released?.Invoke();
    }

    // 부모의 마모 처리를 수행하고 전원 차단·플레이어 소멸 등으로 무효해진 점유를 해제한다.
    protected override void Update() {
        base.Update();
        if (!ReferenceEquals(_heldDevice, null) && !IsHeldBy(_operator)) ClearOccupant();
    }

    // 비활성화되면 트리거 이탈 이벤트가 없어도 장치 점유를 해제한다.
    private void OnDisable() {
        ClearOccupant();
    }
}
