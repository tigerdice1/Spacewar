using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 별도 Room 씬의 시작·퇴장 버튼을 로컬 씬 전환에 연결한다.
/// 현재 네트워크 방 동기화와 팀 변경 기능은 제공하지 않는다.
/// </summary>
public class Room : MonoBehaviour {
    // 기존 씬에 저장된 팀별 목록 컨테이너 참조다. 현재 목록 갱신 경로는 없다.
    public List<Transform> TeamListContents = new List<Transform>();

    // 대기실의 시작 버튼을 누르면 로컬 테스트 게임 씬으로 이동한다.
    public void OnStartButtonClicked() {
        SceneManager.LoadScene("MP_TestingChamber");
    }

    // 기존 버튼 이름을 기준으로 동작을 연결하며 팀 전환 버튼은 비활성화한다.
    private void Start() {
        foreach (Button button in GetComponentsInChildren<Button>(true)) {
            switch (button.name) {
                case "HostGameStart_Btn":
                    button.onClick.AddListener(OnStartButtonClicked);
                    break;
                case "HostGameQuit_Btn":
                    button.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
                    break;
                case "SwitchTeam_Btn":
                    button.interactable = false;
                    break;
            }
        }
    }
}
