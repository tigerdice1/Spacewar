using TMPro;
using UnityEngine;

public class PlayerListItem : MonoBehaviour {
    public TextMeshProUGUI _playerName;

    public void SetPlayerInfo(string playerName) {
        _playerName.text = playerName;
    }
}
