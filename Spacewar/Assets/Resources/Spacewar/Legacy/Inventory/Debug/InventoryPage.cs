using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerInven.UI
{
    // Legacy 인벤토리 화면을 구성하고 슬롯 UI의 입력을 InventoryController에 전달합니다.
    // 데이터 자체의 수정은 컨트롤러와 Inventory 모델이 담당합니다.
    public class InventoryPage : MonoBehaviour
    {
        [SerializeField]
        // 각 슬롯을 만들 때 사용할 포인터 이벤트 처리 UI 프리팹입니다.
        private InventoryItem _itemPrefab;

        [SerializeField]
        private RectTransform _contentPanel;

        [SerializeField]
        private InventoryDescription _itemDescription;

        [SerializeField]
        private MouseFollower _mouseFollower;

        List<InventoryItem> _listOfItems = new List<InventoryItem>();

        // 드래그 원본 슬롯 인덱스이며 -1은 드래그 중인 슬롯이 없음을 뜻합니다.
        private int _currentlyDraggedItemIndex = -1;

        // 슬롯 입력을 실제 데이터 처리로 연결하기 위해 컨트롤러에 알리는 요청 이벤트입니다.
        public event Action<int> OnDescriptionRequested,
                OnItemActionRequested,
                OnStartDragging;

        // 드래그 원본과 드롭 대상의 슬롯 인덱스를 전달합니다.
        public event Action<int,int> OnSwapItems;

        [SerializeField]
        private ItemActionPanel _actionPanel;

        // 화면·드래그 미리보기·아이템 설명을 초기 비표시 상태로 맞춥니다.
        private void Awake(){
            Hide();
            _mouseFollower.Toggle(false);
            _itemDescription.ResetDescription();
        }

        // 슬롯 UI를 생성하고 각 슬롯의 클릭·드래그·드롭 이벤트를 구독합니다.
        public void Initialize(int inventorysize){
            for(int i =0; i < inventorysize; i++)
            {
                InventoryItem _item = Instantiate(_itemPrefab,Vector3.zero,Quaternion.identity);
                _item.transform.SetParent(_contentPanel);
                _listOfItems.Add(_item);
                _item.OnItemClicked += HandleItemSelection;
                _item.OnItemBeginDrag += HandleBeginDrag;
                _item.OnItemDroppedOn += HandleSwap;
                _item.OnItemEndDrag += HandleEndDrag;
                _item.OnRightMouseBtnClick += HandleShowItemActions;
            }
        }

        // 데이터 재표시 전에 모든 슬롯의 내용과 선택 테두리를 지웁니다.
        public void ResetAllItems(){
            foreach(var item in _listOfItems)
            {
                item.ResetData();
                item.Deselect();
            }
        }

        // 선택 아이템 설명을 갱신하고 해당 슬롯만 선택 표시합니다.
        public void UpdateDescription(int itemIndex, Sprite itemImage, string name, string description){
            _itemDescription.SetDescription(itemImage,name,description);
            DeselectAllItems();
            _listOfItems[itemIndex].Select();
        }

        // 지정한 슬롯의 이미지와 수량만 갱신합니다.
        public void UpdateData(int itemIndex,Sprite itemImage, int itemQuantity){
            if(_listOfItems.Count > itemIndex)
            {
                _listOfItems[itemIndex].SetData(itemImage,itemQuantity);
            }
        }

        // 우클릭한 슬롯의 인덱스를 찾아 실제 아이템 동작을 컨트롤러에 요청합니다.
        private void HandleShowItemActions(InventoryItem inventoryItemUI){
            int _index = _listOfItems.IndexOf(inventoryItemUI);
            if(_index == -1){
                return;
            }
            OnItemActionRequested?.Invoke(_index);
        }

        // 드래그가 끝나면 미리보기와 원본 인덱스를 정리합니다.
        private void HandleEndDrag(InventoryItem inventoryItemUI){
            ResetDraggedItem();
        }

        // 드롭한 대상 슬롯과 현재 드래그 원본의 교환을 요청하고 대상 설명을 선택합니다.
        private void HandleSwap(InventoryItem inventoryItemUI){
            int _index = _listOfItems.IndexOf(inventoryItemUI);
            if(_index == -1){
                return;
            }
            OnSwapItems?.Invoke(_currentlyDraggedItemIndex,_index);
            HandleItemSelection(inventoryItemUI);
        }

        // 마우스 미리보기를 숨기고 드래그 원본 인덱스를 비웁니다.
        public void ResetDraggedItem(){
            _mouseFollower.Toggle(false);
            _currentlyDraggedItemIndex = -1;
        }

        // 드래그 원본 인덱스를 기록하고 선택 설명과 드래그 미리보기 생성을 요청합니다.
        private void HandleBeginDrag(InventoryItem inventoryItemUI){
            int _index = _listOfItems.IndexOf(inventoryItemUI);
            if(_index == -1){
                return;
            }
            _currentlyDraggedItemIndex = _index;
            HandleItemSelection(inventoryItemUI);
            OnStartDragging?.Invoke(_index);
        }

        // 마우스를 따라다닐 미리보기 슬롯을 켜고 이미지·수량을 전달합니다.
        public void CreateDraggedItem(Sprite sprite, int quantity){
            _mouseFollower.Toggle(true);
            _mouseFollower.SetData(sprite,quantity);
        }

        // 클릭한 UI를 데이터 슬롯 인덱스로 변환해 설명 갱신을 요청합니다.
        private void HandleItemSelection(InventoryItem inventoryItemUI){
            int _index = _listOfItems.IndexOf(inventoryItemUI);
            if (_index == -1)
                    return;
            OnDescriptionRequested?.Invoke(_index);
        }
        //인벤토리창 on/off
        // 인벤토리 화면을 켜고 이전 선택 상태를 지웁니다.
        public void Show()
        {
            gameObject.SetActive(true);
            ResetSelection();
        }

        // 선택 설명과 모든 슬롯 테두리를 초기화합니다.
        public void ResetSelection(){
            _itemDescription.ResetDescription();
            DeselectAllItems();
        }

        // 동작 패널에 표시할 버튼 이름과 실행 콜백을 전달합니다.
        public void AddAction(string actionName, Action performAction){
            _actionPanel.AddBtn(actionName,performAction);
        }

        // 동작 패널을 열고 선택 슬롯 위치로 이동합니다. 버튼 목록은 Toggle에서 초기화됩니다.
        public void ShowItemAction(int itemIndex){
            _actionPanel.Toggle(true);
            _actionPanel.transform.position = _listOfItems[itemIndex].transform.position;
        }

        // 모든 슬롯의 선택 테두리와 동작 패널을 숨깁니다.
        private void DeselectAllItems(){
            foreach(InventoryItem item in _listOfItems){
                item.Deselect();
            }
            _actionPanel.Toggle(false);
        }
        // 화면을 끄고 진행 중인 드래그 미리보기도 정리합니다.
        public void Hide()
        {
            gameObject.SetActive(false);
            ResetDraggedItem();
        }
    }
}