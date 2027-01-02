using PlayerInven.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// HUD 씬의 Legacy 인벤토리에 FieldItem을 자동으로 넣는 트리거 처리기입니다.
// 현재 기본 게임의 PlayerBase.Inventory와는 별도의 Inventory 에셋을 사용합니다.
public class PickUpSystem : MonoBehaviour
{
   [SerializeField]
   // 습득 결과를 저장할 PlayerInven.Model.Inventory 참조입니다.
   private Inventory _inventoryData;

   // 슬롯에 들어가지 못한 잔여 수량은 월드 아이템에 남기고, 모두 들어갔을 때만 제거합니다.
   private void OnTriggerEnter(Collider collision){
        FieldItem item = collision.GetComponent<FieldItem>();
        if(item != null)
        {
            int reminder = _inventoryData.AddItem(item.InvenItem,item.Quantity);
            if(reminder == 0){
                item.DestroyItem();
            }
            else{
                item.Quantity = reminder;
            }
        }    
   }
}
