using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

namespace PlayerInven.UI
{
    // Legacy 슬롯 하나의 표시와 Unity 포인터 이벤트를 처리합니다.
    // 사용·교환 등 데이터 변경은 이벤트를 구독하는 InventoryPage가 상위로 전달합니다.
    public class InventoryItem : MonoBehaviour,IPointerClickHandler,
        IBeginDragHandler, IEndDragHandler,IDropHandler, IDragHandler
    {
        [SerializeField]
        private Image _itemImage;
        [SerializeField]
        private TMP_Text _quantityTxt;

        [SerializeField]
        private Image _borderImage;

        // 어느 슬롯에서 입력이 발생했는지 자신의 참조를 전달합니다.
        public event Action<InventoryItem> OnItemClicked,
            OnItemDroppedOn,OnItemBeginDrag,OnItemEndDrag,
            OnRightMouseBtnClick;

        // 비어 있는 슬롯에서는 드래그 시작 요청을 발생시키지 않습니다.
        private bool _empty = true;

        // 생성 직후 내용을 비우고 선택 테두리를 숨깁니다.
        public void Awake(){
            ResetData();
            Deselect();
        }

        // 아이템 이미지를 숨기고 슬롯을 빈 상태로 표시합니다.
        public void ResetData(){
            this._itemImage.gameObject.SetActive(false);
            _empty = true;
        }

        // 선택 테두리를 숨깁니다.
        public void Deselect(){
            _borderImage.enabled = false;
        }

        // 아이템 이미지와 수량을 표시하고 드래그 가능한 비어 있지 않은 상태로 전환합니다.
        public void SetData(Sprite sprite, int quantity){ //이미지와 수량 값 전달
            this._itemImage.gameObject.SetActive(true);
            this._itemImage.sprite = sprite;
            this._quantityTxt.text = quantity + "";
            _empty = false;
        }

        // 선택 테두리를 표시합니다.
        public void Select()
        {
            _borderImage.enabled = true;
        }

        

        // 우클릭은 아이템 동작 요청으로, 나머지 클릭은 선택 요청으로 전달합니다.
        public void OnPointerClick(PointerEventData pointerData)
        {
            if(pointerData.button == PointerEventData.InputButton.Right)
            {
                OnRightMouseBtnClick?.Invoke(this);
            }
            else
            {
                OnItemClicked?.Invoke(this);
            }
        }

        // 내용이 있는 슬롯에서만 드래그 시작 이벤트를 알립니다.
        public void OnBeginDrag(PointerEventData eventData){
            if(_empty)
                return;
            OnItemBeginDrag?.Invoke(this);
        }

        // 드래그 종료를 알려 상위 UI가 미리보기를 정리하게 합니다.
        public void OnEndDrag(PointerEventData eventData)
        {
            OnItemEndDrag?.Invoke(this);
        }

        // 이 슬롯에 드롭되었다는 이벤트를 보내 슬롯 교환을 요청합니다.
        public void OnDrop(PointerEventData eventData)
        {
            OnItemDroppedOn?.Invoke(this);
        }
        // 드래그 인터페이스 구현을 위한 빈 콜백입니다. 실제 위치 추적은 MouseFollower가 담당합니다.
        public void OnDrag(PointerEventData eventData)
        {
        }
    }
}