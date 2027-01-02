using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 기존 로비 UI 참조를 유지하면서 접속을 막고 뒤로 가기 동작만 제공한다.
/// </summary>
public class LobbyPanel : MonoBehaviour {
    // 비활성 자식 버튼도 검색한다. 현재 서버 목록 조회나 방 접속은 수행하지 않는다.
    private void Start() {
        foreach (Button button in GetComponentsInChildren<Button>(true)) {
            if (button.name == "Connect_Btn") button.interactable = false;
            if (button.name == "Back_Btn") button.onClick.AddListener(MainMenuController.Instance().OnLobbyBackButtonClicked);
        }
    }
}
