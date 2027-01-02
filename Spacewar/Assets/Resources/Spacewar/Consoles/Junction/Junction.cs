using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Junction : RepairableObject
{
    public float TotalPowerConsumption = 0f;
    [FormerlySerializedAs("_generatorConsole")]
    [SerializeField]
    private PowerGenerator _generator;
    [FormerlySerializedAs("_connectedObjectsList")]
    [SerializeField]
    private List<Electricity> _powerConsumers;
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
    private void SendDemandToGenerator(){
        if (_generator != null){
            _generator.UpdateLoadFromDemand(TotalPowerConsumption);
        }
    }

    // Update is called once per frame
    protected override void Update(){
        base.Update();
        UpdateConsumerPowerStates();
        CalculateTotalPowerConsumption();
        if(_durability > 0f){
            SendDemandToGenerator();
        }
    }
}
