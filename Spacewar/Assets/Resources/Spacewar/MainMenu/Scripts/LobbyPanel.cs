using UnityEngine;
using UnityEngine.UI;

public class LobbyPanel : MonoBehaviour {
    private void Start() {
        foreach (Button button in GetComponentsInChildren<Button>(true)) {
            if (button.name == "Connect_Btn") button.interactable = false;
            if (button.name == "Back_Btn") button.onClick.AddListener(MainMenuController.Instance().OnLobbyBackButtonClicked);
        }
    }
}
