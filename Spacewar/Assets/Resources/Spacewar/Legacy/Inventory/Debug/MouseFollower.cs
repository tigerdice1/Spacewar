using PlayerInven.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Legacy 슬롯을 드래그할 때 마우스를 따라다니는 아이템 미리보기입니다.
public class MouseFollower : MonoBehaviour
{
   [SerializeField]
   private Canvas _canvas;

   [SerializeField]
   private InventoryItem _item;

   // 좌표 변환에 사용할 루트 Canvas와 미리보기 InventoryItem을 찾습니다.
   private void Awake()
   {
        _canvas = transform.root.GetComponent<Canvas>();
        _item = GetComponentInChildren<InventoryItem>();
   }

   // 드래그 중인 아이템의 이미지와 수량을 미리보기 슬롯에 전달합니다.
   public void SetData(Sprite sprite, int quantity)
   {
        _item.SetData(sprite,quantity);
   }

   // 화면의 마우스 좌표를 Canvas 내부 좌표로 바꾼 뒤 월드 위치에 반영합니다.
   private void Update() //스크린좌표로 변환
   {
        Vector2 _position;
         RectTransformUtility.ScreenPointToLocalPointInRectangle(
           (RectTransform)_canvas.transform,
           Input.mousePosition,
           _canvas.worldCamera,
           out _position
         );
         transform.position =  _canvas.transform.TransformPoint(_position);
   }
 
   // 드래그 시작·종료에 맞춰 미리보기 오브젝트를 표시하거나 숨깁니다.
   public void Toggle(bool val)
   {
        Debug.Log($"Item toggled {val}");
        gameObject.SetActive(val);
   }
}
