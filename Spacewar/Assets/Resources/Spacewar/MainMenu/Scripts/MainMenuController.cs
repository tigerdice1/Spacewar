using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Linq;


/// <summary>
/// 메뉴 패널의 표시 상태를 관리하고 로컬 게임 씬을 연다.
/// 각 패널 스크립트는 Instance를 통해 이 컨트롤러의 버튼 처리 메서드를 호출한다.
/// </summary>
public class MainMenuController : MonoBehaviour{

    [Header("Levels To Load")]
    // 비워 두면 기본 싱글플레이 씬인 MP_TestingChamber로 진입한다.
    public string NewGameLevel;
    //private string levelToLoad;
    //[SerializeField] private GameObject noSavedGameDialog = null;
    private static MainMenuController _instance;
    // 현재 메뉴 씬에서 먼저 초기화된 컨트롤러를 반환한다.
    public static MainMenuController Instance(){
        return _instance;
    }

    // 비활성 패널도 포함해 Awake에서 이름으로 찾는 씬 참조다.
    private Transform _mainMenuBtnGroup;
    private Transform _loginPanel;
    private Transform _hostGamePanel;
    private Transform _lobbyPanel;    
    private Transform _loadingPanel;
    private TextMeshProUGUI _loadingPanelText;
    private TextMeshProUGUI _loginErrorText;

    // 메인 버튼 그룹만 보이고 다른 패널을 모두 숨긴다.
    public void ActivateMainpanel(){
        _mainMenuBtnGroup.gameObject.SetActive(true);
        _loginPanel.gameObject.SetActive(false);
        _hostGamePanel.gameObject.SetActive(false);
        _lobbyPanel.gameObject.SetActive(false);
        _loadingPanel.gameObject.SetActive(false);
    }
    // 닉네임 입력 패널만 표시한다. 실제 네트워크 인증은 수행하지 않는다.
    public void ActivateLoginpanel(){
        _mainMenuBtnGroup.gameObject.SetActive(false);
        _loginPanel.gameObject.SetActive(true);
        _hostGamePanel.gameObject.SetActive(false);
        _lobbyPanel.gameObject.SetActive(false);
        _loadingPanel.gameObject.SetActive(false);
    }
    // 방 설정 입력 패널만 표시한다. 현재 방 생성 기능은 비활성 상태다.
    public void ActivateHostpanel(){
        _mainMenuBtnGroup.gameObject.SetActive(false);
        _loginPanel.gameObject.SetActive(false);
        _hostGamePanel.gameObject.SetActive(true);
        _lobbyPanel.gameObject.SetActive(false);
        _loadingPanel.gameObject.SetActive(false);
    }

    // 로비 패널만 표시한다. 현재 접속 버튼의 동작은 연결되어 있지 않다.
    public void ActivateLobbypanel(){
        _mainMenuBtnGroup.gameObject.SetActive(false);
        _loginPanel.gameObject.SetActive(false);
        _hostGamePanel.gameObject.SetActive(false);
        _lobbyPanel.gameObject.SetActive(true);
        _loadingPanel.gameObject.SetActive(false);
    }
    // 로딩 패널을 단독 표시한다. 이 메서드 자체가 씬 로딩을 시작하지는 않는다.
    public void ActivateLoadingpanel(){
        _mainMenuBtnGroup.gameObject.SetActive(false);
        _loginPanel.gameObject.SetActive(false);
        _hostGamePanel.gameObject.SetActive(false);
        _lobbyPanel.gameObject.SetActive(false);
        _loadingPanel.gameObject.SetActive(true);
    }
    // 로그인 버튼의 현재 동작은 메인메뉴로 돌아가는 것이다.
    public void OnLoginButtonClicked() {
        ActivateMainpanel();
    }

    // 로비의 뒤로 가기 버튼이 호출한다.
    public void OnLobbyBackButtonClicked() {
        ActivateMainpanel();
    }

    // 방 설정 패널의 뒤로 가기 버튼이 호출한다.
    public void OnHostBackButtonClicked() {
        ActivateMainpanel();
    }

    // 아래 개별 표시 메서드는 다른 패널의 상태를 변경하지 않는다.
    public void SetMainBtnGroupPanelActive(bool active){
        _mainMenuBtnGroup.gameObject.SetActive(active);
    }

    // 닉네임 입력 패널의 활성 상태만 변경한다.
    public void SetLoginPanelActive(bool active){
        _loginPanel.gameObject.SetActive(active);
    }

    // 방 설정 패널의 활성 상태만 변경한다.
    public void SetHostGamePanelActive(bool active){
        _hostGamePanel.gameObject.SetActive(active);
    }

    // 참가 화면에 해당하는 로비 패널의 활성 상태만 변경한다.
    public void SetJoinGamePanelActive(bool active){
        _lobbyPanel.gameObject.SetActive(active);
    }

    // 다른 화면 위에 로딩 패널을 함께 표시할 때 사용할 수 있다.
    public void SetLoadingPanelActive(bool active){
        _loadingPanel.gameObject.SetActive(active);
    }

    // 로딩 패널의 표시 문구를 갱신한다.
    public void UpdateLoadingPanel(string updateText){
        _loadingPanelText.text = updateText;
    }

    // 닉네임 입력 패널의 오류 표시 문구를 갱신한다.
    public void UpdateLoginErrorMessage(string updateText){
        _loginErrorText.text = updateText;
    }

    // Start 버튼의 진입점이다. SceneLoader를 거치지 않고 지정된 로컬 씬을 연다.
    public void NewGameDialogYes()
    {
        SceneManager.LoadScene(string.IsNullOrWhiteSpace(NewGameLevel) ? "MP_TestingChamber" : NewGameLevel);
    }

    // 저장된 씬을 불러오는 이전 구현이며 현재 실행 경로에는 포함되지 않는다.
    // public void LoadGameDialogYes()
    // {
    //     if(PlayerPrefs.HasKey("SavedLevel"))
    //     {
    //         levelToLoad = PlayerPrefs.GetString("SavedLevel");
    //         SceneManager.LoadScene(levelToLoad);
    //     }
    //     else
    //     {
    //         noSavedGameDialog.SetActive(true);
    //     }
    // }
    // 빌드된 게임의 종료를 요청한다. 에디터의 Play 종료 동작과는 별개다.
    public void OnExitButtonClicked(){
        Application.Quit();
    }

    // 패널 참조를 확보한 뒤 메인 버튼 그룹을 초기 화면으로 표시한다.
    private void Start(){
        ActivateMainpanel();
    }
    // 비활성 상태인 패널까지 찾기 위해 Resources의 전체 Transform을 검색한다.
    // 동일한 이름이 여러 개면 첫 항목을 사용하므로 씬 이름과 참조를 함께 관리해야 한다.
    private void Awake(){
        if(_instance == null){
            _instance = this;
        }
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        _mainMenuBtnGroup = allTransforms.FirstOrDefault(t => t.gameObject.name == "MainMenuBtnGroup");
        _loginPanel = allTransforms.FirstOrDefault(t => t.gameObject.name == "LoginPanel");
        _hostGamePanel = allTransforms.FirstOrDefault(t => t.gameObject.name == "HostGamePanel");
        _lobbyPanel = allTransforms.FirstOrDefault(t => t.gameObject.name == "LobbyPanel");
        _loadingPanel = allTransforms.FirstOrDefault(t => t.gameObject.name == "LoadingPanel");
        _loginErrorText = allTransforms.FirstOrDefault(t => t.gameObject.name == "LoginErrorText").GetComponent<TextMeshProUGUI>();
        _loadingPanelText = allTransforms.FirstOrDefault(t => t.gameObject.name == "LoadingPanelText").GetComponent<TextMeshProUGUI>();
    }
    // 메뉴 전환은 버튼 이벤트로 처리하며 매 프레임 갱신은 사용하지 않는다.
    private void Update(){
        
    }
}
