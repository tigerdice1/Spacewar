using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

// 로컬 승무원의 인벤토리 데이터를 HUD 슬롯에 반영한다. GameManager가 생성 직후 OwnerController를 연결한다.
public class UI_Player : UI_Base
{
    // 이 HUD가 표시할 플레이어를 찾는 기준이다. 컨트롤러의 OwnedPlayer가 실제 승무원 모델이다.
    [FormerlySerializedAs("OwnController")]
    [SerializeField] private PlayerController _ownerController;
    [FormerlySerializedAs("InventoryPicker")]
    [SerializeField] private Transform _slotSelectionIndicator;
    // 인벤토리 자식 순서대로 수집한 슬롯 목록이며 승무원 Inventory의 같은 인덱스를 표시한다.
    [FormerlySerializedAs("InventorySlotList")]
    [SerializeField] private List<UI_InventorySlot> _inventorySlots = new List<UI_InventorySlot>();
    [FormerlySerializedAs("PlayerUI")]
    [SerializeField] private Transform _playerUiRoot;
    [FormerlySerializedAs("clickedObject")]
    [SerializeField] private GameObject _clickedObject;
    
    [FormerlySerializedAs("_ownPlayer")]
    [SerializeField] private PlayerBase _ownedPlayer;
    [FormerlySerializedAs("_inventory")]
    [SerializeField] private Transform _inventoryRoot;

    public PlayerController OwnerController{
        get => _ownerController;
        set => _ownerController = value;
    }

    // 0부터 시작하는 실제 슬롯 인덱스로 선택 표시를 옮긴다. 숫자키 변환은 입력 처리기가 담당한다.
    public void MoveInventoryPicker(int slotIndex){
        Transform slotPosition = _inventorySlots[slotIndex].transform;
        _slotSelectionIndicator.position = slotPosition.position;
    }

    // 커서 아래 UI를 검사해 선택 표시를 옮기는 보조 메서드이다. 현재 마우스 입력에서 호출되지 않는다.
    public void DetectClickedUIElement(){
        GraphicRaycaster graphicRaycaster = _playerUiRoot.GetComponent<GraphicRaycaster>();
        EventSystem eventSystem = EventSystem.current;
        // PointerEventData 생성 및 마우스 포인터 위치 설정
        PointerEventData pointerData = new PointerEventData(eventSystem);
        pointerData.position = Input.mousePosition;
        // Raycast 결과를 저장할 리스트 생성
        List<RaycastResult> raycastResults = new List<RaycastResult>();

        // GraphicRaycaster를 통해 Raycast 수행
        graphicRaycaster.Raycast(pointerData, raycastResults);

        // Raycast 결과 처리
        foreach (RaycastResult result in raycastResults){
            _clickedObject = result.gameObject;
            Transform slotPosition = result.gameObject.transform;
            _slotSelectionIndicator.position = slotPosition.position;
        }
    }

    // 승무원의 슬롯 데이터를 HUD에 전달한다. 슬롯 생성·소모·아이템 사용은 처리하지 않는다.
    private void UpdateInventoryList(){
        if(_ownedPlayer.Inventory.Count != 0){
            for(int i = 0; i < _ownedPlayer.Inventory.Count; i++){
                _inventorySlots[i].ItemData = _ownedPlayer.Inventory[i];
            }
        }
    }
    // 스폰 시 연결된 컨트롤러에서 실제 승무원을 찾는다. 이 Start는 UI_Base.Start를 호출하지 않는다.
    void Start(){
        _ownedPlayer = _ownerController.OwnedPlayer.GetComponent<PlayerBase>();
    }

    // 프리팹의 PlayerUI/Inventory/InventoryPicker 이름을 기준으로 표시 요소를 찾고 슬롯 목록을 구성한다.
    void Awake(){
        _playerUiRoot = transform.Find("PlayerUI");
        _inventoryRoot = _playerUiRoot.Find("Inventory");
        _slotSelectionIndicator = _playerUiRoot.Find("InventoryPicker");
        int childCount = _inventoryRoot.childCount;

        for (int i = 0; i < childCount; i++){
            Transform child = _inventoryRoot.GetChild(i);
            _inventorySlots.Add(child.GetComponent<UI_InventorySlot>());
        }
    }
    // 매 프레임 인벤토리 변경을 읽어 각 슬롯의 표시 데이터에 반영한다.
    void Update(){
        UpdateInventoryList();
    }
}
