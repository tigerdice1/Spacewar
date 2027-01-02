using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
// 같은 오브젝트의 Toggle 상태를 읽어 Image에 켜짐·꺼짐 스프라이트를 교체한다.
public class UI_SpriteChanger : MonoBehaviour
{
    public Toggle toggle; // Toggle 컴포넌트
    public Image targetImage; // 스프라이트가 적용될 Image 컴포넌트
    public Sprite onSprite; // Toggle이 켜졌을 때 사용할 스프라이트
    public Sprite offSprite; // Toggle이 꺼졌을 때 사용할 스프라이트

    // Toggle과 Image를 캐시하고 값 변경 리스너를 등록한 뒤 최초 상태를 표시한다.
    void Start(){
        toggle = GetComponent<Toggle>();
        targetImage = GetComponent<Image>();
        // Toggle 상태에 따라 스프라이트 변경
        toggle.onValueChanged.AddListener(delegate { ToggleValueChanged(toggle); });

        // 시작할 때도 상태에 맞는 스프라이트 설정
        UpdateSprite(toggle.isOn);
    }

    // Toggle 값이 변경될 때 호출되는 함수
    void ToggleValueChanged(Toggle change){
        UpdateSprite(change.isOn);
    }

    // isOn 값에 따라 스프라이트를 변경하는 함수
    void UpdateSprite(bool isOn){
        if (isOn){
            targetImage.sprite = onSprite;
        }
        else{
            targetImage.sprite = offSprite;
        }
    }
}
