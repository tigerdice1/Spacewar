using UnityEngine;
using UnityEngine.UI;

// UI_Base를 상속하는 발전기 화면. 전원 Toggle을 연결하고 자식 계기에 발전기를 전달한다.
public class UI_PowerGenerator : UI_Base {
    // PowerGenerator.Awake에서 이 화면이 표시할 발전기를 지정한다.
    public PowerGenerator PowerGenerator;
    [SerializeField] private Toggle _powerToggle;
    [SerializeField] private UI_Radial_Load _loadGauge;
    [SerializeField] private UI_Radial_Temperature _temperatureGauge;
    [SerializeField] private UI_FuelBar _fuelBar;

    // 인스펙터에서 연결하지 않은 UI를 자식에서 찾고 각 계기와 전원 변경 이벤트를 연결한다.
    protected override void Start() {
        base.Start();
        if (!_powerToggle) _powerToggle = GetComponentInChildren<Toggle>(true);
        if (!_loadGauge) _loadGauge = GetComponentInChildren<UI_Radial_Load>(true);
        if (!_temperatureGauge) _temperatureGauge = GetComponentInChildren<UI_Radial_Temperature>(true);
        if (!_fuelBar) _fuelBar = GetComponentInChildren<UI_FuelBar>(true);
        if (_loadGauge) _loadGauge.PowerGenerator = PowerGenerator;
        if (_temperatureGauge) _temperatureGauge.PowerGenerator = PowerGenerator;
        if (_fuelBar) _fuelBar.PowerGenerator = PowerGenerator;
        if (_powerToggle) {
            if (PowerGenerator) _powerToggle.SetIsOnWithoutNotify(PowerGenerator.IsRunning);
            _powerToggle.onValueChanged.AddListener(OnToggleValueChanged);
        }
    }

    // 화면이 파괴될 때 등록했던 Toggle 리스너를 해제한다.
    private void OnDestroy() {
        if (_powerToggle) _powerToggle.onValueChanged.RemoveListener(OnToggleValueChanged);
    }

    // Toggle의 변경값을 연결된 발전기의 가동 상태에 반영한다.
    private void OnToggleValueChanged(bool isOn) {
        if (PowerGenerator) PowerGenerator.SetGeneratorState(isOn);
    }
}
