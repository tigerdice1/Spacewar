using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using Photon.Pun;
using Photon.Realtime;
using PhotonHashtable = ExitGames.Client.Photon.Hashtable;
using System.Linq;

public class Room : MonoBehaviourPunCallbacks
{
    public List<Transform> TeamListContents = new List<Transform>();
    private GameObject _playerListItem;
    private string _playerListItemPath = "Spacewar/MainMenu/PlayerListItem";
    private Button _startButton;
    private Button _switchTeamButton;
    private Button _quitButton;


    private void UpdatePlayerList(){
        Player[] players = PhotonNetwork.PlayerList;
        foreach(Player player in players){
            AddPlayerToTeam(player);
        }
    }
    private void SetPlayerTeam(Transform team, Player targetPlayer){
        if (PhotonNetwork.IsConnectedAndReady && PhotonNetwork.InRoom){
            PhotonHashtable teamProperties = 
            team == TeamListContents[0] ? 
            new PhotonHashtable{
                {"Team", 0}
            } : new PhotonHashtable{
                {"Team", 1}
            };
            targetPlayer.SetCustomProperties(teamProperties);
        }
    }



    private void AddPlayerToTeam(Player player){
        foreach (Transform team in TeamListContents){
            foreach (Transform child in team){
                PlayerListItem item = child.GetComponent<PlayerListItem>();
                if (item != null && item.Player == player){
                    // 플레이어가 이미 목록에 있으면 업데이트하지 않음
                    return;
                }
            }
        }
        Transform targetTeamContainer = TeamListContents[0].childCount <= TeamListContents[1].childCount ? TeamListContents[0] : TeamListContents[1];
        GameObject go = Instantiate(_playerListItem, targetTeamContainer);
        PlayerListItem newItem = go.GetComponent<PlayerListItem>();
        SetPlayerTeam(targetTeamContainer, player);
        newItem.Player = player;
    }

    private void AddPlayerToTeam(Player player, Transform targetTeamContainer){
        GameObject go = Instantiate(_playerListItem, targetTeamContainer);
        PlayerListItem newItem = go.GetComponent<PlayerListItem>();
        SetPlayerTeam(targetTeamContainer, player);
        newItem.Player = player;
    }

    private Transform RemovePlayerFromTeam(Player player){
        foreach (Transform team in TeamListContents){
            foreach (Transform child in team){
                PlayerListItem item = child.GetComponent<PlayerListItem>();
                if (item != null && item.Player == player){
                    Destroy(child.gameObject);
                    Transform targetTeamContainer = TeamListContents[0] == team ? TeamListContents[1] : TeamListContents[0];
                    return targetTeamContainer;
                }
            }
        }
        return null;
    }

    public override void OnPlayerEnteredRoom(Player newPlayer){
        UpdatePlayerList();
    }   

    public override void OnPlayerLeftRoom(Player otherPlayer){
        RemovePlayerFromTeam(otherPlayer);
    }

    public override void OnJoinedRoom(){
        UpdatePlayerList();
    }

    public void SwitchTeam(){
        Player[] players = PhotonNetwork.PlayerList;
         foreach(Player player in players){
            if(player.IsLocal){
                Transform targetTeamContainer = RemovePlayerFromTeam(player);
                AddPlayerToTeam(player, targetTeamContainer);
            }
         }
    }

    public void OnStartButtonClicked(){
        SceneLoader.Instance().LoadPhotonNetworkScene("MP_TestingChamber");
    }
    // Start is called before the first frame update
    void Start(){
        if(!NetworkManager.Instance().IsMasterClient()){
            _startButton.gameObject.SetActive(false);
        }
        _startButton.onClick.AddListener(OnStartButtonClicked);
        _quitButton.onClick.AddListener(NetworkManager.Instance().LeaveRoom);
        _switchTeamButton.onClick.AddListener(SwitchTeam);
        UpdatePlayerList();
    }

    void Awake(){
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        TeamListContents.Add(allTransforms.FirstOrDefault(t => t.gameObject.name == "Team1 Content"));
        TeamListContents.Add(allTransforms.FirstOrDefault(t => t.gameObject.name == "Team2 Content"));
        _playerListItem = Resources.Load<GameObject>(_playerListItemPath);
        _startButton = allTransforms.FirstOrDefault(t => t.gameObject.name == "HostGameStart_Btn").GetComponent<Button>();
        _switchTeamButton = allTransforms.FirstOrDefault(t => t.gameObject.name == "SwitchTeam_Btn").GetComponent<Button>();
        _quitButton = allTransforms.FirstOrDefault(t => t.gameObject.name == "HostGameQuit_Btn").GetComponent<Button>();
        
    }
    // Update is called once per frame
    void Update(){
        
    }
}
