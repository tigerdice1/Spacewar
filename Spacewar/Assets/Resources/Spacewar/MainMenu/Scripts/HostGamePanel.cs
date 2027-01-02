using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 방 설정 패널의 입력값을 NetworkManager에 보관하고 뒤로 가기 버튼을 연결한다.
/// 현재 멀티플레이가 비활성화되어 실제 방 생성 버튼은 사용할 수 없다.
/// </summary>
public class HostGamePanel : MonoBehaviour
{
    // 패널 바로 아래의 이름이 정해진 자식에서 찾는 UI 요소다.
    private Button _createRoomButton;
    private Button _backButton;
    private TMP_InputField _roomNameInputField;
    private TMP_InputField _maxPlayersInputField;
    // 다른 컴포넌트가 초기화된 뒤 입력 완료 이벤트와 뒤로 가기 동작을 연결한다.
    void Start()
    {
        _createRoomButton.interactable = false;
        _backButton.onClick.AddListener(MainMenuController.Instance().OnHostBackButtonClicked);
        _roomNameInputField.onEndEdit.AddListener(NetworkManager.Instance().SetServerName);
        _maxPlayersInputField.onEndEdit.AddListener(NetworkManager.Instance().SetMaxPlayer);
    }
    // 비활성 상태의 패널에서도 자체 초기화 시 이름으로 UI 참조를 확보한다.
    void Awake(){
        for (int i = 0; i < transform.childCount; i++){
            if(transform.GetChild(i).gameObject.name == "HostGamebtn_Start"){
                _createRoomButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "HostGamebtn_Back"){
                _backButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "ServerNameInputField"){
                _roomNameInputField = transform.GetChild(i).gameObject.GetComponent<TMP_InputField>();
            }
            if(transform.GetChild(i).gameObject.name == "MaxPlayerInputField"){
                _maxPlayersInputField = transform.GetChild(i).gameObject.GetComponent<TMP_InputField>();
            }
        }
    }
    // 입력 완료 이벤트를 사용하므로 매 프레임 처리할 작업은 없다.
    void Update()
    {
        
    }
}
