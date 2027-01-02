using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Room : MonoBehaviour {
    public List<Transform> TeamListContents = new List<Transform>();

    public void OnStartButtonClicked() {
        SceneManager.LoadScene("MP_TestingChamber");
    }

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
