using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 메인메뉴의 버튼을 찾아 화면 전환과 게임 시작 동작에 연결한다.
/// 현재는 로컬 게임 시작과 종료만 연결하며 멀티플레이 버튼은 비활성화한다.
/// </summary>
public class MainMenuBtnGroupPanel : MonoBehaviour
{
    // Awake에서 자식 오브젝트의 이름을 기준으로 찾는 버튼 참조다.
    private Button _startButton;
    private Button _hostButton;
    private Button _joinButton;
    private Button _settingsButton;
    private Button _exitButton;
    // 메뉴 컨트롤러의 Awake가 끝난 뒤 버튼 이벤트를 등록한다.
    void Start()
    {
        _startButton.onClick.AddListener(MainMenuController.Instance().NewGameDialogYes);
        _hostButton.interactable = false;
        _joinButton.interactable = false;
        // 설정 버튼은 참조만 보관하며 아직 클릭 동작을 구현하지 않았다.
        //_settingsButton.onClick.AddListener();
        _exitButton.onClick.AddListener(MainMenuController.Instance().OnExitButtonClicked);
    }
    // 씬의 버튼 이름을 바꾸면 이 검색 조건도 함께 갱신해야 한다.
    void Awake(){
        for (int i = 0; i < transform.childCount; i++){
            if(transform.GetChild(i).gameObject.name == "Start_Btn"){
                _startButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "Host_Btn"){
                _hostButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "Join_Btn"){
                _joinButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "Settings_Btn"){
                _settingsButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "Exit_Btn"){
                _exitButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
        }
    }
    // 버튼은 이벤트로 처리하므로 매 프레임 실행할 작업은 없다.
    void Update()
    {
        
    }
}
