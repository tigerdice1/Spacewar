using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{
    #region Public Variables
    [FormerlySerializedAs("_playerModels")]
    public GameObject[] _playerModelPrefabs;
    [FormerlySerializedAs("_playerController")]
    public GameObject _playerControllerPrefab;
    [FormerlySerializedAs("_playerUI")]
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

    #endregion Private Variables
    
    #region Public Properties
    public static GameManager Instance(){
        return _instance;
    }

    public bool IsDebugMode{
        get => _isDebugMode;
    }

    #endregion Public Properties

    private void SpawnLocalPlayer() {
        if (_playerModelPrefabs == null || _playerModelPrefabs.Length == 0 ||
            !_playerModelPrefabs[0] || !_playerControllerPrefab) {
            Debug.LogError("Missing local crew prefabs.", this);
            return;
        }
        GameObject model = Instantiate(_playerModelPrefabs[0], Vector3.zero, Quaternion.identity);
        GameObject controller = Instantiate(_playerControllerPrefab, Vector3.zero, Quaternion.identity);
        BindLocalCrew(model, controller, _playerUIPrefab);
    }

    private void BindLocalCrew(GameObject model, GameObject controller, GameObject uiPrefab) {
        if (!model || !controller || !controller.TryGetComponent(out PlayerController player)) {
            Debug.LogError("Missing player model or controller.", this);
            return;
        }
        player.OwnedPlayer = model;
        if (!uiPrefab) return;

        GameObject hud = Instantiate(uiPrefab, Vector3.zero, Quaternion.identity);
        if (!hud.TryGetComponent(out UI_Player playerUI)) return;
        playerUI.OwnController = player;
        if (controller.TryGetComponent(out UIManager uiManager)) uiManager.SetPlayerUI(playerUI);
    }

    private void Awake() {
        if (!_instance) _instance = this;
    }

    private void Start() {
        if (_instance == this && !FindAnyObjectByType<PlayerController>()) SpawnLocalPlayer();
    }
}
