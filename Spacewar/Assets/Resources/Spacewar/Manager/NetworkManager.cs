using UnityEngine;

// Menu input only. Keep the existing scene bindings while multiplayer is disabled.
public class NetworkManager : MonoBehaviour {
    private static NetworkManager _instance;
    public string PlayerName { get; set; }
    public string SelectedRoomName { get; set; }
    public string ServerName { get; private set; }
    public byte MaxPlayers { get; private set; }

    public static NetworkManager Instance(){
        return _instance;
    }

    public void SetServerName(string serverName) {
        ServerName = serverName;
    }

    public void SetMaxPlayer(string maxPlayers) {
        byte.TryParse(maxPlayers, out byte count);
        MaxPlayers = count;
    }

    void Awake(){
        if(_instance == null){
            _instance = this;
        }
    }

}
