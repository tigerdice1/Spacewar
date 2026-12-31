using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class UIManager : MonoBehaviourPunCallbacks
{
    public bool IsOtherUIVisible;
    private UI_Base _playerUI;
    [SerializeField]
    private UI_Base _otherUI;
    private CanvasGroup _playerUICanvasGroup;
    private CanvasGroup _otherUICanvasGroup;

    public void SetPlayerUI(UI_Base playerUI){
        _playerUI = playerUI;
        _playerUICanvasGroup = _playerUI.GetComponent<CanvasGroup>();
    }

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

    public UI_Base GetPlayerUI(){
        return _playerUI;
    }

    public UI_Base GetOtherUI(){
        return _otherUI;
    }


    public void SetPlayerUIVisible(bool isVisible){
        if(_playerUICanvasGroup != null){
            _playerUICanvasGroup.interactable = isVisible;
            _playerUICanvasGroup.blocksRaycasts = isVisible;
            _playerUICanvasGroup.alpha = isVisible ? 1f : 0f;
        }
    }

    public void HideObjectUI(){
        if(IsOtherUIVisible){
            _otherUICanvasGroup.interactable = false;
            _otherUICanvasGroup.alpha = 0.0f;
            _otherUICanvasGroup.blocksRaycasts= false;
            IsOtherUIVisible = false;
        }
    }
    public void SetUIVisible(bool isVisible){
        _otherUICanvasGroup.interactable = isVisible;
        _otherUICanvasGroup.blocksRaycasts = isVisible;
        _otherUICanvasGroup.alpha = isVisible ? 1f : 0f;
        IsOtherUIVisible = isVisible;
    }

    private void Initialize(){
        UI_Player uiPlayer = _playerUI.gameObject.GetComponent<UI_Player>();
        Transform slotPosition = uiPlayer.InventorySlotList[0].transform;
        uiPlayer.InventoryPicker.transform.position = slotPosition.position;
    }
    // Start is called before the first frame update
    void Start(){
        if(photonView.IsMine){
            Initialize();
        }
    }
}
