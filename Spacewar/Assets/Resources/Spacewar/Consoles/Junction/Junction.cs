using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// 수리 가능한 분전함. 소비 장치의 전원 상태를 바꾸고 소비량 합계를 발전기에 전달한다.
public class Junction : RepairableObject
{
    public float TotalPowerConsumption = 0f;
    [FormerlySerializedAs("_generatorConsole")]
    [SerializeField]
    // 전원 상태를 읽고 부하 수요를 전달할 발전기. 씬의 직렬화 참조로 연결한다.
    private PowerGenerator _generator;
    [FormerlySerializedAs("_connectedObjectsList")]
    [SerializeField]
    // 전력을 공급할 장치 목록. 각 장치의 현재 소비량을 합산한다.
    private List<Electricity> _powerConsumers;
    // 누락된 소비 장치를 건너뛰고 현재 PowerConsumption의 합계를 계산한다.
    private void CalculateTotalPowerConsumption(){
        TotalPowerConsumption = 0f;
        if (_powerConsumers != null){
            foreach (Electricity consumer in _powerConsumers){
                if (consumer != null){
                    TotalPowerConsumption += consumer.PowerConsumption;
                }
            }
        }
    }
    // 발전기가 꺼지면 모든 소비 장치를 OFF로, 켜지면 OFF 장치만 IDLE로 바꾼다.
    private void UpdateConsumerPowerStates(){
        if (_generator != null && _generator.IsRunning){
            if (_powerConsumers != null){
                foreach (var obj in _powerConsumers){
                    if (obj != null){
                        if (obj.State == CustomTypes.ElectricState.OFF){
                            obj.SetActiveState(CustomTypes.ElectricState.IDLE);
                        }
                    }
                }
            }
        }
        else{
            if (_powerConsumers != null){
                foreach (var obj in _powerConsumers){
                    if (obj != null){
                        obj.SetActiveState(CustomTypes.ElectricState.OFF);
                    }
                }
            }
        }
    }
    // 소비 전력 합계를 발전기의 목표 부하 계산에 전달한다.
    private void SendDemandToGenerator(){
        if (_generator != null){
            _generator.UpdateLoadFromDemand(TotalPowerConsumption);
        }
    }

    // 마모·전원 상태·소비량을 순서대로 갱신하고 내구도가 남아 있으면 발전기에 수요를 보낸다.
    protected override void Update(){
        base.Update();
        UpdateConsumerPowerStates();
        CalculateTotalPowerConsumption();
        if(_durability > 0f){
            SendDemandToGenerator();
        }
    }
}
