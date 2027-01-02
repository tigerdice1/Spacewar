using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이전 아이템 보정값 설계입니다. 지정 구간에서 정수 값을 추출합니다.
public class ItemBuffs : MonoBehaviour{
    //private Attributes _attribute;
    private int _value;
    private int _min;
    private int _max;
    // 구간을 보관한 뒤 최초 보정값을 생성합니다. 일반적인 Unity 컴포넌트 초기화 경로는 아닙니다.
    public ItemBuffs(int min, int max){
        _min = min;
        _max = max;
        GenerateValue();
    }
    // 정수 Random.Range를 사용하므로 최소값은 포함하고 최대값은 포함하지 않습니다.
    public void GenerateValue(){  //랜덤값
        _value = UnityEngine.Random.Range(_min, _max);
    }
}
