using TMPro;
using UnityEngine;

/// <summary>
/// 플레이어 목록의 한 행에 외부에서 전달받은 이름을 표시한다.
/// 현재 접속자 목록을 조회하거나 갱신하는 네트워크 기능은 포함하지 않는다.
/// </summary>
public class PlayerListItem : MonoBehaviour {
    // 목록 프리팹에서 연결하는 이름 표시용 TMP 텍스트다.
    public TextMeshProUGUI _playerName;

    // 행을 생성하거나 재사용할 때 표시 이름을 지정한다.
    public void SetPlayerInfo(string playerName) {
        _playerName.text = playerName;
    }
}
