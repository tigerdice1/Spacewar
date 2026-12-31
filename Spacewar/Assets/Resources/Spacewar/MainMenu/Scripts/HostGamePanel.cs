using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HostGamePanel : MonoBehaviour
{
    private Button _createRoomButton;
    private Button _backButton;
    private TMP_InputField _roomNameInputField;
    private TMP_InputField _maxPlayersInputField;
    // Start is called before the first frame update
    void Start()
    {
        _createRoomButton.onClick.AddListener(MainMenuController.Instance().OnHostStartButtonClicked);
        _backButton.onClick.AddListener(MainMenuController.Instance().OnHostBackButtonClicked);
        _roomNameInputField.onEndEdit.AddListener(NetworkManager.Instance().SetRoomName);
        _maxPlayersInputField.onEndEdit.AddListener(NetworkManager.Instance().SetMaxPlayersFromText);
    }
    void Awake(){
        for (int i = 0; i < transform.childCount; i++){
            if(transform.GetChild(i).gameObject.name == "HostGamebtn_Start"){
                _createRoomButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "HostGamebtn_Back"){
                _backButton = transform.GetChild(i).gameObject.GetComponent<Button>();
            }
            if(transform.GetChild(i).gameObject.name == "ServerNameInputField"){
                _roomNameInputField = transform.GetChild(i).gameObject.GetComponent<TMP_InputField>();
            }
            if(transform.GetChild(i).gameObject.name == "MaxPlayerInputField"){
                _maxPlayersInputField = transform.GetChild(i).gameObject.GetComponent<TMP_InputField>();
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
