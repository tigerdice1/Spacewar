using PlayerInven.Model;
using PlayerInven.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PlayerInven
{
    // HUD 씬의 Legacy Inventory 데이터와 InventoryPage UI를 연결합니다.
    // 현재 MainMenu → MP_TestingChamber 경로의 PlayerBase.Inventory와는 별개의 시스템입니다.
    public class InventoryController : MonoBehaviour
    {
        [SerializeField]
        // 선택·드래그·사용 요청을 보내고 슬롯 표시를 갱신할 UI입니다.
        private InventoryPage _inventoryUI;

        [SerializeField]
        // 아이템·수량·상태를 저장하는 Legacy ScriptableObject입니다.
        private Inventory _inventoryData;

        [SerializeField]
        // 초기화 직후 인벤토리에 넣을 아이템 목록입니다.
        private List<ItemSlot> _initialSlots = new List<ItemSlot>();

        // UI 슬롯과 이벤트를 먼저 준비한 뒤 데이터를 초기화해 최초 변경부터 표시되게 합니다.
        private void Start(){
            PrepareUI();
            PrepareInvenData();
        }

        // 데이터 변경 이벤트를 구독하고 비어 있지 않은 초기 슬롯들을 추가합니다.
        private void PrepareInvenData(){
            _inventoryData.Initialize();
            _inventoryData.OnInventoryUpdated += UpdateInventoryUI;
            foreach(var item in _initialSlots)
            {
                if(item.GetIsEmpty)
                    continue;
                _inventoryData.AddItem(item);
            }
        }
        // 전체 표시를 비운 뒤 전달된 비어 있지 않은 슬롯에 이미지와 수량을 채웁니다.
        private void UpdateInventoryUI(Dictionary<int, ItemSlot>inventoryState){
            _inventoryUI.ResetAllItems();
            foreach(var item in inventoryState)
            {
                _inventoryUI.UpdateData(item.Key,
                item.Value.Item.ItemImage,
                item.Value.Quantity);
            }
        }
        // 데이터 크기만큼 UI 슬롯을 만들고 설명·교환·드래그·사용 요청을 구독합니다.
        private void PrepareUI()
        {
            _inventoryUI.Initialize(_inventoryData.GetSize);
            this._inventoryUI.OnDescriptionRequested += HandleDescriptionRequest;
            this._inventoryUI.OnSwapItems += HandleSwapItems;
            this._inventoryUI.OnStartDragging += HandleDragging;
            this._inventoryUI.OnItemActionRequested += HandleItemActionRequest;
        }
        // 사용 가능한 인터페이스를 확인합니다. 소모 표식이 있으면 동작 실행 전에 수량을 하나 제거합니다.
        private void HandleItemActionRequest(int itemIndex){
            ItemSlot _itemSlot = _inventoryData.GetItemAt(itemIndex);
            if(_itemSlot.GetIsEmpty){
                return;
            }
            IDestroyableItem destroyableItem = _itemSlot.Item as IDestroyableItem;
            if(destroyableItem != null){
                _inventoryData.RemoveItem(itemIndex,1);
            }
            IItemAction itemAction = _itemSlot.Item as IItemAction;
            if(itemAction != null){
                itemAction.PerformAction(gameObject,_itemSlot.ItemState);
            }
        }

        // 드래그를 시작한 슬롯이 비어 있지 않으면 마우스 미리보기에 해당 아이템을 표시합니다.
        private void HandleDragging(int itemIndex){
            ItemSlot _itemSlot = _inventoryData.GetItemAt(itemIndex);
            if(_itemSlot.GetIsEmpty)
                return;
            _inventoryUI.CreateDraggedItem(_itemSlot.Item.ItemImage,_itemSlot.Quantity);
        }

        // UI에서 받은 원본·목적지 인덱스를 데이터의 슬롯 교환으로 전달합니다.
        private void HandleSwapItems(int itemIndex_1, int itemIndex_2){
            _inventoryData.SwapItems(itemIndex_1,itemIndex_2);
        }

        // 선택 슬롯의 아이템과 매개변수를 설명 패널에 전달하며 빈 슬롯이면 선택을 초기화합니다.
        private void HandleDescriptionRequest(int itemIndex){
            ItemSlot _itemSlot = _inventoryData.GetItemAt(itemIndex);
            if(_itemSlot.GetIsEmpty)
            {
                _inventoryUI.ResetSelection();
                return;
            }
                
            Item _item = _itemSlot.Item;
            string _description = PrepareDescription(_itemSlot);
            _inventoryUI.UpdateDescription(itemIndex,_item.ItemImage,_item.Name,_description);
        }

        // 아이템 설명 뒤에 매개변수별 현재 값과 기본값을 덧붙입니다.
        private string PrepareDescription(ItemSlot itemSlot){
            StringBuilder sb =new StringBuilder();
            sb.Append(itemSlot.Item.Description);
            sb.AppendLine();
            for(int i =0;i < itemSlot.ItemState.Count;i++){
                sb.Append($"{itemSlot.ItemState[i].ItemParameter.ParamName}"+
                $":{itemSlot.ItemState[i].Value}/" + 
                $"{itemSlot.Item.DefaultParameterList[i].Value}");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        // 이 Legacy 컴포넌트가 자체적으로 I 키를 읽습니다. 현재 PlayerInputHandler의 이벤트와는 별개입니다.
        private void Update(){ //작동 테스트
            if(Input.GetKeyDown(KeyCode.I)){
                ToggleInventory();
            }
        }
        // 인벤토리를 열 때 최신 데이터를 표시하고, 이미 열려 있으면 숨깁니다.
        public void ToggleInventory()
        {
            if (!_inventoryUI.isActiveAndEnabled)
            {
                _inventoryUI.Show();
                foreach(var item in _inventoryData.GetCurrentInventoryState()){
                    _inventoryUI.UpdateData(item.Key,
                        item.Value.Item.ItemImage,
                        item.Value.Quantity);
                }
            }
            else
            {
                _inventoryUI.Hide();
            }
        }
    }
}
