using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// RepairableObject를 상속하는 발전기. 분전함의 수요에 따라 부하·연료·온도를 갱신한다.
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
    // 씬에 연결된 분전함 참조. 현재 수요 전달은 Junction이 발전기를 호출하는 방향으로 수행한다.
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

    // 발전기 UI의 Toggle이 가동 여부를 요청할 때 호출한다.
    public void SetGeneratorState(bool isOn){
        IsRunning = isOn;
    }
    // 연료를 더하는 방식이 아니라 전달받은 값으로 현재 연료량을 설정한다.
    public void Refuel(float fuelAmount){
        CurrentFuel = fuelAmount;
    }
    // Junction이 합산한 소비 전력으로 목표 부하율을 구하고 현재 부하를 서서히 맞춘다.
    public void UpdateLoadFromDemand(float powerDemand){
        // 목표로드율을 구합니다.
        // 목표 부하율은 Clamp로 0~120% 범위에 제한합니다.
        // 현재로드율을 목표로드율까지 서서히 조정합니다.
        float targetLoadPercent = RatedPower > 0f ? (powerDemand / RatedPower) * 100f : 0f;
        float clampedLoadPercent = Mathf.Clamp(targetLoadPercent, 0.0f, 120.0f);
        LoadPercent = Mathf.Lerp(LoadPercent, clampedLoadPercent, Time.deltaTime * 2.0f);
    }

    #endregion Public Methods

    #region Protected Methods

    // 공통 마모를 적용한 뒤 내구도가 소진되면 발전기 가동을 멈춘다.
    protected override void ApplyWear(){
        base.ApplyWear();
        if(_durability <= 0f){
            _durability = 0f;
            IsRunning = false;
        }
    }

    #endregion Protected Methods

    #region Private Methods
    
    // 가동 여부와 부하율을 기준으로 목표 온도를 정하고 현재 온도를 보간한다.
    private void UpdateTemperature(){
        // 가동 중 부하율이 50% 이상이면 목표 온도를 5000 * 1.2로 두고 부하에 비례해 접근합니다.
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
    // 임계 온도를 넘긴 누적 시간을 검사하고 오래 유지되면 과열 처리 메서드를 호출한다.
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
    // 과열 알림만 기록한다. 실제 장치 손상·폭발은 아직 구현되지 않았다.
    private void HandleCriticalOverheat(){
        // 임계 상태에 대한 처리 로직 구현
        Debug.LogWarning("발전기가 임계 상태에 도달했습니다!");
        // 추가 액션 구현 필요
    }

    // 연료가 소진되면 값을 0으로 맞추고 가동 상태를 해제한다.
    private void ShutdownIfOutOfFuel(){
        // 현재 연료량이 0 이하라면 발전기의 전원을 끕니다.
        if (CurrentFuel <= 0.0f){
            CurrentFuel = 0.0f;
            IsRunning = false;
        }
    }
    // 부하와 효율에 비례해 연료를 소모하고 정격 출력에서 현재 출력을 계산한다.
    private void ConsumeFuelAndUpdateOutput(){
        // 현재로드율 / (효율^2) 만큼 현재 연료량에서 뺍니다.
        // 출력은 최대출력 / 100 * 현재로드율
        CurrentFuel -= (LoadPercent / Mathf.Max(1f, _efficiencyPercent * _efficiencyPercent)) * Time.deltaTime;
        _outputPower = RatedPower / 100.0f * LoadPercent;
    }

    #endregion Private Methods

    // 연결된 UI에 발전기 참조를 주고 처음에는 화면을 숨긴다.
    protected void Awake(){
        if (ConsoleUI && ConsoleUI.TryGetComponent(out UI_PowerGenerator panel)) {
            panel.PowerGenerator = this;
            SetPanelVisible(false);
        }
    }
    // PlayerController의 상호작용 요청에 따라 화면 표시와 UI 입력 차단을 함께 전환한다.
    public bool SetPanelVisible(bool visible) {
        if (!ConsoleUI || !ConsoleUI.TryGetComponent(out CanvasGroup group)) return false;
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
        return true;
    }

    // 시작 시 부모에서 제공하는 초기화 확장 지점을 실행한다.
    protected void Start(){
        Initialize();
    }
    // 온도는 항상 갱신하고 연료·출력·과열·마모는 가동 중인 분기에서 처리한다.
    protected override void Update(){
        UpdateTemperature();
        if (IsRunning){
            ShutdownIfOutOfFuel();
            ConsumeFuelAndUpdateOutput();
            UpdateOverheatState();
            ApplyWear();
        }
    }
    // 물리 프레임에서 수행할 추가 발전기 동작은 현재 없다.
    protected void FixedUpdate(){

    }
}
