using UnityEngine;
using UnityEngine.UI;

public class UI_PowerGenerator : UI_Base {
    public PowerGenerator PowerGenerator;
    [SerializeField] private Toggle _powerToggle;
    [SerializeField] private UI_Radial_Load _loadGauge;
    [SerializeField] private UI_Radial_Temperature _temperatureGauge;
    [SerializeField] private UI_FuelBar _fuelBar;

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

    private void OnDestroy() {
        if (_powerToggle) _powerToggle.onValueChanged.RemoveListener(OnToggleValueChanged);
    }

    private void OnToggleValueChanged(bool isOn) {
        if (PowerGenerator) PowerGenerator.SetGeneratorState(isOn);
    }
}
