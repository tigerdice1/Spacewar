using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 플레이어·함선·발전기 화면이 공통으로 사용하는 UI 부모. 자신의 CanvasGroup 참조를 제공한다.
public class UI_Base : MonoBehaviour
{
    // 화면 투명도와 상호작용을 제어할 때 사용할 CanvasGroup. Start에서 같은 오브젝트의 컴포넌트를 얻는다.
    public CanvasGroup UICanvasGroup;
    // UI가 시작될 때 화면 제어용 CanvasGroup을 캐시한다.
    protected virtual void Start(){
        UICanvasGroup = gameObject.GetComponent<CanvasGroup>();
    }
}
