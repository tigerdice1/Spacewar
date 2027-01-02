using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 체력 값을 슬라이더와 색상으로 표시하는 UI 컴포넌트이다. 체력 계산이나 피해 판정은 담당하지 않는다.
public class HPSystem : MonoBehaviour{

    // 인스펙터에서 체력 슬라이더, 체력 비율별 색상, 채움 이미지를 연결한다.
    [SerializeField]
    private Slider _slider;
    [SerializeField]
    private Gradient _gradient;
    [SerializeField]
    private Image _fill;

    // 최대 체력을 설정하고 현재 표시도 최대값으로 채운다.
    public void SetMaxHP(float _health){
        _slider.maxValue = _health;
        _slider.value = _health;
        _fill.color = _gradient.Evaluate(1f);
    }

    // 현재 체력과 최대 체력 대비 비율에 따른 색상을 갱신한다.
    public void SetHP(float _health){
        _slider.value = _health; 
        _fill.color = _gradient.Evaluate(_slider.normalizedValue);
    }
}
