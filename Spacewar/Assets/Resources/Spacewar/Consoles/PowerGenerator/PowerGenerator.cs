using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PowerGenerator : RepairableObject{
    #region Public Variables

    [FormerlySerializedAs("CurrentThermal")]
    public float CurrentTemperature;
    [FormerlySerializedAs("CriticalThermal")]
    public float CriticalTemperature;
    public float CurrentFuel;
    [FormerlySerializedAs("MaxFuel")]
    public float FuelCapacity;
    [FormerlySerializedAs("MaxPower")]
    public float RatedPower;
    [Range(0, 120)]
    [FormerlySerializedAs("Load")]
    public float LoadPercent;
    [FormerlySerializedAs("IsPowered")]
    public bool IsRunning;

    #endregion Public Variables

    #region Private Variables

    [SerializeField]
    private Junction _connectedJunction;
    [SerializeField]
    [Range(0, 100)]
    [FormerlySerializedAs("_efficiency")]
    private float _efficiencyPercent;
    [SerializeField]
    private float _outputPower;
    
    [SerializeField]
    [FormerlySerializedAs("_criticalThermalTimer")]
    private float _overheatLimitSeconds;
    [SerializeField]
    [FormerlySerializedAs("_isCritical")]
    private bool _isOverheating;

    /* 시간계산용 변수 */
    private float _fuelTimer;
    private float _overheatElapsedSeconds;

    #endregion Private Variables

    #region Public Methods

    public void SetGeneratorState(bool isOn){
        IsRunning = isOn;
    }
    public void Refuel(float fuelAmount){
        CurrentFuel = fuelAmount;
    }
    public void UpdateLoadFromDemand(float powerDemand){
        // 목표로드율을 구합니다.
        // 목표로드율은 0% 보다 낮거나 100% 보다 클 수 없으므로 Clamp로 범위를 제한합니다.
        // 현재로드율을 목표로드율까지 서서히 조정합니다.
        float targetLoadPercent = RatedPower > 0f ? (powerDemand / RatedPower) * 100f : 0f;
        float clampedLoadPercent = Mathf.Clamp(targetLoadPercent, 0.0f, 120.0f);
        LoadPercent = Mathf.Lerp(LoadPercent, clampedLoadPercent, Time.deltaTime * 2.0f);
    }

    #endregion Public Methods

    #region Protected Methods

    protected override void ApplyWear(){
        base.ApplyWear();
        if(_durability <= 0f){
            _durability = 0f;
            IsRunning = false;
        }
    }

    #endregion Protected Methods

    #region Private Methods
    
    private void UpdateTemperature(){
        // 전원이 켜진 상태이고 로드율이 50% 보다 높을경우, 5000도까지 로드율에 비례해서 서서히 증가
        // 50% 보다 적을경우, 2500도까지 서서히 감소
        // 전원이 꺼질 경우 0도까지 온도 감소
        if (IsRunning){
            float targetTemperature = LoadPercent < 50.0f ? 2500.0f : 5000.0f * 1.2f;
            float temperatureChangeRate = LoadPercent * 0.01f;
            CurrentTemperature = Mathf.Lerp(CurrentTemperature, targetTemperature, Time.deltaTime * temperatureChangeRate);
        }
        else{
            CurrentTemperature = Mathf.Lerp(CurrentTemperature, 0.0f, Time.deltaTime * 0.5f);
        }
    }
    private void UpdateOverheatState(){
        // 현재 온도가 임계온도보다 높을 경우 임계온도 타이머 작동
        // 현재 온도가 임계온도보다 낮아지면 임계온도 타이머 초기화
        // 임계온도 타이머가 지정된 시간만큼 경과시 액션
        if (CurrentTemperature > CriticalTemperature){
            _overheatElapsedSeconds += Time.deltaTime;
            _isOverheating = true;

            if (_overheatElapsedSeconds >= _overheatLimitSeconds){
                // 임계온도 도달 후 시간 경과 이후 액션
                // 예: 발전기 손상, 폭발 등
                HandleCriticalOverheat();
            }
        }
        else{
            _overheatElapsedSeconds = 0.0f;
            _isOverheating = false;
        }
    }
    private void HandleCriticalOverheat(){
        // 임계 상태에 대한 처리 로직 구현
        Debug.LogWarning("발전기가 임계 상태에 도달했습니다!");
        // 추가 액션 구현 필요
    }

    private void ShutdownIfOutOfFuel(){
        // 현재 연료량이 0 이하라면 발전기의 전원을 끕니다.
        if (CurrentFuel <= 0.0f){
            CurrentFuel = 0.0f;
            IsRunning = false;
        }
    }
    private void ConsumeFuelAndUpdateOutput(){
        // 현재로드율 / (효율^2) 만큼 현재 연료량에서 뺍니다.
        // 출력은 최대출력 / 100 * 현재로드율
        CurrentFuel -= (LoadPercent / Mathf.Max(1f, _efficiencyPercent * _efficiencyPercent)) * Time.deltaTime;
        _outputPower = RatedPower / 100.0f * LoadPercent;
    }

    #endregion Private Methods

    protected void Awake(){
        if (ConsoleUI && ConsoleUI.TryGetComponent(out UI_PowerGenerator panel)) {
            panel.PowerGenerator = this;
            SetPanelVisible(false);
        }
    }
    public bool SetPanelVisible(bool visible) {
        if (!ConsoleUI || !ConsoleUI.TryGetComponent(out CanvasGroup group)) return false;
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
        return true;
    }

    protected void Start(){
        Initialize();
    }
    protected override void Update(){
        UpdateTemperature();
        if (IsRunning){
            ShutdownIfOutOfFuel();
            ConsumeFuelAndUpdateOutput();
            UpdateOverheatState();
            ApplyWear();
        }
    }
    protected void FixedUpdate(){

    }
}
