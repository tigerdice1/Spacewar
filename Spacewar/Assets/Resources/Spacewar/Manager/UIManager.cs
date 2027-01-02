using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// HUD와 별도 장치 UI의 CanvasGroup 표시·입력 차단을 관리하는 보조 컴포넌트이다.
// 현재 PlayerController 프리팹에는 부착되지 않아 GameManager의 선택적 연결은 실행되지 않는다.
public class UIManager : MonoBehaviour
{
    // 장치 UI 표시 상태와 연결된 UI·CanvasGroup 참조를 보관한다.
    public bool IsOtherUIVisible;
    private UI_Base _playerUI;
    [SerializeField]
    private UI_Base _otherUI;
    private CanvasGroup _playerUICanvasGroup;
    private CanvasGroup _otherUICanvasGroup;

    // 플레이어 HUD를 등록하고 표시·입력 제어에 사용할 CanvasGroup을 확보한다.
    public void SetPlayerUI(UI_Base playerUI){
        _playerUI = playerUI;
        _playerUICanvasGroup = _playerUI.GetComponent<CanvasGroup>();
    }

    // 별도 장치 UI를 연결하거나 null로 해제한다.
    public void SetOtherUI(UI_Base otherUI){
        _otherUI = otherUI;
        if(_otherUI == null){
            _otherUICanvasGroup = null;
            return;
        }
        else{
            _otherUICanvasGroup = _otherUI.GetComponent<CanvasGroup>();
        }
    }

    // 연결된 플레이어 HUD를 반환한다.
    public UI_Base GetPlayerUI(){
        return _playerUI;
    }

    // 연결된 장치 UI를 반환한다.
    public UI_Base GetOtherUI(){
        return _otherUI;
    }


    // HUD의 투명도와 상호작용·레이캐스트 차단을 함께 전환한다.
    public void SetPlayerUIVisible(bool isVisible){
        if(_playerUICanvasGroup != null){
            _playerUICanvasGroup.interactable = isVisible;
            _playerUICanvasGroup.blocksRaycasts = isVisible;
            _playerUICanvasGroup.alpha = isVisible ? 1f : 0f;
        }
    }

    // 표시 중인 장치 UI를 숨기고 입력 차단도 해제한다.
    public void HideObjectUI(){
        if(IsOtherUIVisible){
            _otherUICanvasGroup.interactable = false;
            _otherUICanvasGroup.alpha = 0.0f;
            _otherUICanvasGroup.blocksRaycasts= false;
            IsOtherUIVisible = false;
        }
    }
    // 등록된 장치 UI의 표시 상태를 바꾼다. 호출 전에 SetOtherUI로 CanvasGroup 연결이 필요하다.
    public void SetUIVisible(bool isVisible){
        _otherUICanvasGroup.interactable = isVisible;
        _otherUICanvasGroup.blocksRaycasts = isVisible;
        _otherUICanvasGroup.alpha = isVisible ? 1f : 0f;
        IsOtherUIVisible = isVisible;
    }

    // 연결된 HUD의 첫 인벤토리 칸으로 선택 표시를 맞춘다.
    private void Initialize(){
        UI_Player uiPlayer = _playerUI.gameObject.GetComponent<UI_Player>();
        uiPlayer.MoveInventoryPicker(0);
    }
    // HUD가 이미 연결된 경우에만 선택 표시 초기화를 수행한다.
    void Start(){
        if (_playerUI) Initialize();
    }
}
