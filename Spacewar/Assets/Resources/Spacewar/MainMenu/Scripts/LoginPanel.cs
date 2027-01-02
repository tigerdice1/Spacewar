using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 닉네임 입력을 메뉴 데이터에 저장하고 로그인 버튼을 메인메뉴 복귀에 연결한다.
/// 현재 계정 인증이나 서버 접속을 수행하는 컴포넌트는 아니다.
/// </summary>
public class LoginPanel : MonoBehaviour
{
    // Awake에서 자식 이름으로 찾는 버튼과 TMP 입력창이다.
    private Button _loginButton;
    private TMP_InputField _nickNameInputField;

    // 입력을 마친 닉네임을 메뉴용 NetworkManager에 보관한다.
    void OnEndEdit(string nickname){
        NetworkManager.Instance().PlayerName = nickname;
    }
    // 씬의 Login_Btn과 NickNameInputField 이름을 기준으로 참조를 찾는다.
    void Awake(){
        for (int i = 0; i < transform.childCount; i++){
            if(transform.GetChild(i).gameObject.name == "Login_Btn"){
                _loginButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "NickNameInputField"){
                _nickNameInputField = transform.GetChild(i).gameObject.GetComponent<TMP_InputField>();
            }
        }
    }
    // 닉네임 저장과 메인메뉴 복귀 동작을 각 UI 이벤트에 등록한다.
    void Start(){
        _loginButton.onClick.AddListener(MainMenuController.Instance().OnLoginButtonClicked);
        _nickNameInputField.onEndEdit.AddListener(OnEndEdit);
    }

    // UI 이벤트 외에 매 프레임 실행할 작업은 없다.
    void Update()
    {
        
    }
}
