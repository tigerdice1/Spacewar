using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Realtime;
using Photon.Pun;
using CustomTypes;

public class GameManager : MonoBehaviourPunCallbacks
{
    #region Public Variables
    public GameObject[] _playerModelPrefabs;
    public GameObject _playerControllerPrefab;
    public GameObject _playerUIPrefab;
    
    #endregion Public Variables
    
    #region Private Variables
    private static GameManager _instance;
    [SerializeField]
    private bool _isDebugMode = false;
    [SerializeField]
    private CustomTypes.Coordinate2D _mapSize;
    [SerializeField]
    private int _minAsteroidAreaCount;
    
    [SerializeField]
    private int _maxAsteroidAreaCount;

    [SerializeField]
    private AsteroidArea _asteroidArea;
    [SerializeField]
    private List<AsteroidArea> _asteroidAreas;

    private List<Player> _team1Players = new List<Player>();
    private List<Player> _team2Players = new List<Player>();

    #endregion Private Variables
    
    #region Public Properties
    public static GameManager Instance(){
        return _instance;
    }

    public bool IsDebugMode{
        get => _isDebugMode;
    }

    #endregion Public Properties

    private void GroupPlayersByTeam(){
        Player[] players = PhotonNetwork.PlayerList;
        foreach(Player player in players){
            if(player.CustomProperties.ContainsKey("Team")){
                if((int)player.CustomProperties["Team"] == 0){
                    _team1Players.Add(player);
                }
                else if((int)player.CustomProperties["Team"] == 1){
                        _team2Players.Add(player);
                }
            }
        }
    }

    private void SpawnNetworkPlayer(){
            int modelIndex = Random.Range(0, _playerModelPrefabs.Length);
            string selectedModelName = _playerModelPrefabs[modelIndex].name;

            // Photon Custom Properties에 선택된 모델 저장
            /*
            ExitGames.Client.Photon.Hashtable playerProps = new ExitGames.Client.Photon.Hashtable();
            playerProps.Add("playerModel", selectedModelName);
            PhotonNetwork.LocalPlayer.SetCustomProperties(playerProps);
            */

            // 모델 인스턴스화
            GameObject playerModel = PhotonNetwork.Instantiate(PrefabPath.PlayerModelPrefabPath, Vector3.zero, Quaternion.identity);
            playerModel.transform.SetParent(null);
            // 추가로, 캐릭터 컨트롤러 등을 부착하는 코드를 여기에 작성
            GameObject playerController = PhotonNetwork.Instantiate(PrefabPath.PlayerControllerPrefabPath, Vector3.zero, Quaternion.identity);
            GameObject playerUIPrefab = Resources.Load<GameObject>(PrefabPath.PlayerUIPrefabPath);
            GameObject playerUI = Instantiate(playerUIPrefab, Vector3.zero, Quaternion.identity);
            
            playerController.GetComponent<PlayerController>().DefaultControlObject = playerModel;
            playerUI.GetComponent<UI_Player>().OwnController = playerController.GetComponent<PlayerController>();
            
            playerController.GetComponent<UIManager>().SetPlayerUI(playerUI.GetComponent<UI_Base>());
            
            //GameObject playerUI = Instantiate(_playerUIPrefab, Vector3.zero, Quaternion.identity);
           //playerUI.GetComponent<UI_Player>().OwnController = playerController.GetComponent<PlayerController>();
            //playerController.GetComponent<PlayerController>().PlayerUI = playerUI; 
    }

        private void SpawnDebugPlayer(){
            // 모델 인스턴스화
            GameObject playerModel = Instantiate(_playerModelPrefabs[0], Vector3.zero, Quaternion.identity);
            // 추가로, 캐릭터 컨트롤러 등을 부착하는 코드를 여기에 작성
            playerModel.transform.SetParent(null);
            
            GameObject playerController = Instantiate(_playerControllerPrefab, Vector3.zero, Quaternion.identity);
            playerController.GetComponent<PlayerController>().DefaultControlObject = playerModel;
            GameObject playerUI = Instantiate(_playerUIPrefab, Vector3.zero, Quaternion.identity);
            playerUI.GetComponent<UI_Player>().OwnController = playerController.GetComponent<PlayerController>();
            playerController.GetComponent<UIManager>().SetPlayerUI(playerUI.GetComponent<UI_Base>());
            
    }

    void Awake(){
        if(_instance == null){
            _instance = this;
        }
    }

    // Start is called before the first frame update
    void Start(){
        if(IsDebugMode){
            //SpawnDebugPlayer();
        }
        else if(PhotonNetwork.IsConnected){
            GroupPlayersByTeam();
            SpawnNetworkPlayer(); 
        }
        
            /*
            int asteroidAreaCount = UnityEngine.Random.Range(_minAsteroidAreaCount, _maxAsteroidAreaCount);
            for(int i = 0; i < asteroidAreaCount; i++){
            _asteroidAreas.Add(Instantiate(_asteroidArea));
            */
    } 

    // Update is called once per frame
    void Update()
    {
        
    }
}
