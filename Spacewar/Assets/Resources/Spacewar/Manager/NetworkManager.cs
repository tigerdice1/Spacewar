using UnityEngine;

// 멀티플레이가 비활성화된 현재 구조에서는 네트워크 연결이나 동기화를 수행하지 않는다.
// 이름·방 선택·서버명·최대 인원 같은 메뉴 입력값만 보관하는 기존 씬 연결용 컴포넌트이다.
public class NetworkManager : MonoBehaviour {
    private static NetworkManager _instance;
    public string PlayerName { get; set; }
    public string SelectedRoomName { get; set; }
    public string ServerName { get; private set; }
    public byte MaxPlayers { get; private set; }

    // 메뉴에서 사용하는 대표 입력값 보관 인스턴스를 반환한다.
    public static NetworkManager Instance(){
        return _instance;
    }

    // 메뉴 입력 필드에서 받은 서버명을 저장한다. 서버 접속을 실행하지 않는다.
    public void SetServerName(string serverName) {
        ServerName = serverName;
    }

    // 문자열 인원수를 byte로 변환해 저장한다. 변환에 실패하면 0이 저장된다.
    public void SetMaxPlayer(string maxPlayers) {
        byte.TryParse(maxPlayers, out byte count);
        MaxPlayers = count;
    }

    // 메뉴 씬의 대표 인스턴스를 등록한다.
    void Awake(){
        if(_instance == null){
            _instance = this;
        }
    }

}
