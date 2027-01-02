using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// 개별 장치의 전력 상태와 소비량을 관리한다. Junction이 상태를 바꾸고 콘솔·조명이 결과를 읽는다.
public class Electricity : MonoBehaviour
{
    #region Public Variables
    // 전력 우선순위용 값. 현재 분전함 코드에는 우선순위에 따른 분배 처리가 없다.
    public int Priority;
    #endregion Public Variables

    #region Private Variables

    /* 전력을 사용하는 이 장치의 현재 소비량과 상태별 목표 소비량을 저장한다. */
    // 현재 전력 소모량을 저장하는 변수입니다.
    [SerializeField]
    [Tooltip("현재 전력 소모량을 저장하는 변수입니다.")]
    private float _powerConsumption;

    // 전원은 켜져있지만 사용하지 않는 상태일때의 전력 소모 최대치를 지정하는 변수입니다.
    [SerializeField]
    [Tooltip("전원은 켜져있지만 사용하지 않는 상태일때의 전력 소모 최대치를 지정하는 변수입니다.")]
    [FormerlySerializedAs("_powerIdle")]
    private float _idlePowerConsumption;

    // 전원이 켜져있고 사용중일 때 전력 소모 최대치를 지정하는 변수입니다.
    [SerializeField]
    [Tooltip("전원이 켜져있고 사용중일 때 전력 소모 최대치를 지정하는 변수입니다.")]
    [FormerlySerializedAs("_powerActive")]
    private float _activePowerConsumption;

    // 전원이 켜져있고 사용중일 때 전력 소모 최대치를 지정하는 변수입니다.
    [SerializeField]
    [Tooltip("전원이 켜져있는지 확인하는 변수입니다.")]
    private bool _isPowered;

    // 현재 전자기계의 상태를 저장하는 변수입니다.
    private CustomTypes.ElectricState _state;

    private Coroutine _playingCoroutine;
    #endregion Private Variables

    #region  Properties
    public bool IsPowered{
        set => _isPowered = value;
        get => _isPowered;
    }
    public float PowerConsumption{
        set => _powerConsumption = value;
        get => _powerConsumption;
    }
    public float PowerIdle{
        set => _idlePowerConsumption = value;
        get => _idlePowerConsumption;
    }
    public float PowerActive{
        set => _activePowerConsumption = value;
        get => _activePowerConsumption;
    }

    public CustomTypes.ElectricState State{
        get => _state;
        private set => _state = value;
    }
    #endregion  Properties

    #region Coroutines
    // 소비량을 목표값 쪽으로 보간하다 허용 오차 안에 들어오면 목표값으로 맞춘다.
    IEnumerator UpdatePowerConsumptionCoroutine(float targetValue){
        while (!CustomTypes.MathExt.Approximately(_powerConsumption, targetValue)){
            _powerConsumption = Mathf.Lerp(_powerConsumption, targetValue, Time.deltaTime);
            yield return null;
        }
        _powerConsumption = targetValue;
    }
    #endregion Coroutines

    #region Public Methods
    // 전원 상태를 지정하는 함수입니다. 외부에서 호출되는 함수입니다.
    // 상태가 바뀔 때만 소비량 전환을 시작한다. ACTIVE API는 현재 콘솔 점유 코드에서 호출하지 않는다.
    public void SetActiveState(CustomTypes.ElectricState newState){
        if (State == newState) return;
        State = newState;

        switch (State){
            case CustomTypes.ElectricState.OFF:
                SetPowerConsumption(false);
                break;
            case CustomTypes.ElectricState.IDLE:
                SetPowerConsumption(true);
                break;
            case CustomTypes.ElectricState.ACTIVE:
                if (_playingCoroutine != null){
                    StopCoroutine(_playingCoroutine);
                }
                    _playingCoroutine = StartCoroutine(UpdatePowerConsumptionCoroutine(_activePowerConsumption));
                break;
        }
    }

    // 현재 소비량이 대기 소비량의 90% 이상인지로 IsPowered를 계산한다.
    public void CheckPowerState(){
        if(_powerConsumption >= _idlePowerConsumption * 0.9f){
            _isPowered = true;
        }
        else{
            _isPowered = false;
        }
    }
    #endregion Public Methods

    #region Private Methods

    // 전원의 켜고 끔을 지정하는 함수입니다. 외부에서 호출되지 않습니다.
    private void SetPowerConsumption(bool isOn){
        // 전원이 켜지면 전력 소모량을 대기전력 소모량으로 변경합니다. 
        
        if(isOn){
            if (_playingCoroutine != null){
                StopCoroutine(_playingCoroutine);
            }
            _playingCoroutine = StartCoroutine(UpdatePowerConsumptionCoroutine(_idlePowerConsumption));
        }
        else{
            if (_playingCoroutine != null){
                StopCoroutine(_playingCoroutine);
            }
            _playingCoroutine = StartCoroutine(UpdatePowerConsumptionCoroutine(0f));
        }
    }

    // 초기 전원 상태를 OFF로 요청한다. 이미 OFF이면 SetActiveState는 변경 없이 반환한다.
    private void Initialize(){
        SetActiveState(CustomTypes.ElectricState.OFF);
    }
    #endregion Private Methods
    // 장치의 시작 전원 상태를 초기화한다.
    void Start(){
        Initialize();
    }

    // 상태 변경 요청을 확인하고 보간 중인 소비량을 기준으로 전력 공급 여부를 갱신한다.
    void Update(){
        SetActiveState(_state);
        CheckPowerState();
    }
}
