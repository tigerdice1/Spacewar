using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlayerInven.Model
{
    [CreateAssetMenu]
    // HUD 씬 등에서 쓰는 Legacy 인벤토리 데이터입니다. 슬롯 변경을 이벤트로 UI에 알립니다.
    // 현재 기본 싱글플레이의 PlayerBase.Inventory와 데이터를 공유하지 않습니다.
    public class Inventory : ScriptableObject
    {
        [SerializeField]
        // 고정된 크기의 슬롯 목록입니다. 빈 슬롯도 ItemSlot 값으로 유지합니다.
        private List<ItemSlot> _inventoryItems;
        [SerializeField]
        private int _size = 4;

        public int GetSize{
            get => _size;
        }

        // 비어 있지 않은 슬롯을 인덱스와 함께 전달하며 InventoryController가 구독합니다.
        public event Action<Dictionary<int,ItemSlot>> OnInventoryUpdated;

        // 설정된 크기만큼 빈 슬롯을 새로 만듭니다. 이전 슬롯 내용은 초기화됩니다.
        public void Initialize(){
            _inventoryItems = new List<ItemSlot>();
            for (int i =0;i<_size;i++){
                _inventoryItems.Add(ItemSlot.GetEmptyItem());
            }
        }

        // 지정한 수량을 빼고 0 이하가 되면 빈 슬롯으로 바꾼 뒤 변경을 알립니다.
        public void RemoveItem(int itemIndex,int amount){
            if(_inventoryItems.Count > itemIndex){
                if(_inventoryItems[itemIndex].GetIsEmpty){
                    return;
                }
                int reminder = _inventoryItems[itemIndex].Quantity - amount;
                if(reminder<=0){
                    _inventoryItems[itemIndex] = ItemSlot.GetEmptyItem();
                }
                else{
                    _inventoryItems[itemIndex] = _inventoryItems[itemIndex]
                        .ChangeQuantity(reminder);
                }
                InformAboutChange();
            }
        }

        // 겹침 가능 여부에 따라 슬롯을 채우고, 넣지 못한 잔여 수량을 반환합니다.
        public int AddItem(Item item,int quantity,List<ItemParam> itemState = null){
            if(!item.GetIsStackable){
                for (int i =0;i<_inventoryItems.Count;i++){
                    while(quantity > 0 && !IsInventoryFull()){
                        quantity -= AddItemToFirstFreeSlot(item,1, itemState);
                    }
                    InformAboutChange();
                    return quantity;
                }
            }
            quantity = AddStackableItem(item,quantity);
            InformAboutChange();
            return quantity;
        }

        // 첫 빈 슬롯에 아이템과 수량을 넣으며 매개변수 목록을 복사해 개별 상태를 만듭니다.
        private int AddItemToFirstFreeSlot(Item item,int quantity
            ,List<ItemParam> itemState = null){
            ItemSlot newItem = new ItemSlot{
                Item = item,
                Quantity= quantity,
                ItemState = 
                new List<ItemParam>(itemState == null ? item.DefaultParameterList : itemState)
            };
            
            for(int i =0;i<_inventoryItems.Count;i++){
                if(_inventoryItems[i].GetIsEmpty){
                    _inventoryItems[i] = newItem;
                    return quantity;
                }
            }
            return 0;
        }

        // 빈 슬롯이 하나도 남지 않았는지 확인합니다.
        private bool IsInventoryFull()
            => !_inventoryItems.Where(Item =>Item.GetIsEmpty).Any();

        // 동일 에셋의 기존 묶음부터 채운 뒤 남은 수량을 빈 슬롯에 나누어 넣습니다.
        private int AddStackableItem(Item item, int quantity){
            for(int i =0;i<_inventoryItems.Count;i++){
                if(_inventoryItems[i].GetIsEmpty){
                    continue;
                }
                if(_inventoryItems[i].Item.GetID == item.GetID){
                    int amountPossibleToTake =
                    _inventoryItems[i].Item.MaxStackSize - _inventoryItems[i].Quantity;
                    if(quantity>amountPossibleToTake){
                        _inventoryItems[i] = _inventoryItems[i]
                            .ChangeQuantity(_inventoryItems[i].Item.MaxStackSize);
                        quantity -= amountPossibleToTake;
                    }
                    else{
                        _inventoryItems[i] = _inventoryItems[i]
                            .ChangeQuantity(_inventoryItems[i].Quantity + quantity);
                        InformAboutChange();
                        return 0;
                    }
                }
            }
            while(quantity>0 && !IsInventoryFull()){
                int newQuantity = Mathf.Clamp(quantity,0,item.MaxStackSize);
                quantity -= newQuantity;
                AddItemToFirstFreeSlot(item,newQuantity);
            }
            return quantity;
        }

        // 초기 슬롯 등에서 아이템과 수량만 가져와 추가합니다. 전달된 ItemState는 복사하지 않습니다.
        public void AddItem(ItemSlot item)
        {
            AddItem(item.Item,item.Quantity);
        }

        // UI에 보낼 수 있도록 빈 슬롯을 제외한 현재 상태를 인덱스별로 반환합니다.
        public Dictionary<int, ItemSlot> GetCurrentInventoryState(){
            Dictionary<int, ItemSlot> returnValue =
                new Dictionary<int, ItemSlot>();
            for(int i  =0; i<_inventoryItems.Count;i++){
                if(_inventoryItems[i].GetIsEmpty)
                    continue;
                returnValue[i] = _inventoryItems[i];
            }
            return returnValue;
        }

        // 슬롯의 값 복사본을 반환합니다. 전달할 인덱스의 유효성은 호출 측에서 보장해야 합니다.
        public ItemSlot GetItemAt(int itemIndex){
            return _inventoryItems[itemIndex];
        }

        // 두 슬롯의 아이템·수량·상태를 통째로 교환하고 변경 이벤트를 발행합니다.
        public void SwapItems(int itemIndex_1,int itemIndex_2){
            ItemSlot item1 = _inventoryItems[itemIndex_1];
            _inventoryItems[itemIndex_1] = _inventoryItems[itemIndex_2];
            _inventoryItems[itemIndex_2] = item1;
            InformAboutChange(); 
        }

        // 현재 비어 있지 않은 슬롯 목록으로 구독 중인 UI를 갱신하도록 알립니다.
        private void InformAboutChange(){ // 변경됐다는것을 UI에 알리는 함수
            OnInventoryUpdated?.Invoke(GetCurrentInventoryState());
        }
    }
    [Serializable]
    // Legacy 인벤토리 한 칸의 아이템, 수량, 개별 매개변수 상태를 보관하는 값 형식입니다.
    public struct ItemSlot
    {
        [SerializeField]
        private int _quantity;
        [SerializeField]
        private Item _item;
        
        public List<ItemParam> ItemState;

        private bool _isEmpty => _item == null;

        public int Quantity{
            get => _quantity;
            set => _quantity = value;
        }
        public Item Item{
            get => _item;
            set => _item =value;
        }
        public bool GetIsEmpty{
            get => _isEmpty;
        }

        // 아이템 참조는 유지하고 수량을 바꾼 새 슬롯을 반환하며 상태 목록도 복사합니다.
        public ItemSlot ChangeQuantity(int newQuantity){
            return new ItemSlot{
                _item = this._item,
                _quantity = newQuantity,
                ItemState = new List<ItemParam>(this.ItemState)
            };
        }
        
        // 아이템 참조가 없고 수량이 0인 빈 슬롯을 생성합니다.
        public static ItemSlot GetEmptyItem()
            => new ItemSlot
            {
                _item = null,
                _quantity = 0,
                ItemState = new List<ItemParam>()
            };
    }
}