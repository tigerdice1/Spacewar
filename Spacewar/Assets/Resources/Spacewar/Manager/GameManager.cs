using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// 게임 씬에서 로컬 승무원·컨트롤러·HUD를 생성하고 서로 연결하는 시작 지점이다.
public class GameManager : MonoBehaviour
{
    #region Public Variables
    // 씬에 저장된 기존 필드명을 읽어 모델, 조종기, HUD 프리팹 연결을 유지한다.
    [FormerlySerializedAs("_playerModels")]
    public GameObject[] _playerModelPrefabs;
    [FormerlySerializedAs("_playerController")]
    public GameObject _playerControllerPrefab;
    [FormerlySerializedAs("_playerUI")]
    public GameObject _playerUIPrefab;
    
    #endregion Public Variables
    
    #region Private Variables
    // 씬의 대표 매니저 참조이다. 대표 인스턴스만 로컬 스폰을 시작한다.
    private static GameManager _instance;
    [SerializeField]
    private bool _isDebugMode = false;
    // 맵·소행성 생성용 설정 필드이다. 현재 로컬 플레이 시작 경로에서는 맵 생성에 사용하지 않는다.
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
    // 현재 씬의 대표 GameManager를 반환한다.
    public static GameManager Instance(){
        return _instance;
    }

    // 인스펙터에 저장된 디버그 모드 여부를 외부에 제공한다.
    public bool IsDebugMode{
        get => _isDebugMode;
    }

    #endregion Public Properties

    // 첫 모델 프리팹과 컨트롤러를 원점에 만들고 HUD 연결 단계로 넘긴다.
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

    // 컨트롤러에 승무원을 지정한 뒤 HUD가 같은 컨트롤러를 참조하게 한다.
    // UIManager 연결은 선택적이며 현재 PlayerController 프리팹에는 해당 컴포넌트가 없다.
    private void BindLocalCrew(GameObject model, GameObject controller, GameObject uiPrefab) {
        if (!model || !controller || !controller.TryGetComponent(out PlayerController player)) {
            Debug.LogError("Missing player model or controller.", this);
            return;
        }
        player.OwnedPlayer = model;
        if (!uiPrefab) return;

        GameObject hud = Instantiate(uiPrefab, Vector3.zero, Quaternion.identity);
        if (!hud.TryGetComponent(out UI_Player playerUI)) return;
        playerUI.OwnerController = player;
        if (controller.TryGetComponent(out UIManager uiManager)) uiManager.SetPlayerUI(playerUI);
    }

    // 대표 인스턴스가 없을 때만 자신을 등록한다.
    private void Awake() {
        if (!_instance) _instance = this;
    }

    // 대표 매니저이고 활성 플레이어 컨트롤러가 없을 때만 생성하여 중복 스폰을 피한다.
    private void Start() {
        if (_instance == this && !FindAnyObjectByType<PlayerController>()) SpawnLocalPlayer();
    }
}
