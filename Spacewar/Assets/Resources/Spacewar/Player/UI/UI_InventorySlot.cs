using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 인벤토리 한 칸의 ItemData를 받아 썸네일 Image에 표시한다.
public class UI_InventorySlot : MonoBehaviour
{
    // UI_Player가 승무원 인벤토리의 해당 슬롯 데이터를 연결한다.
    public CustomTypes.ItemData ItemData;

    private Image image;

    // 썸네일이 바뀐 경우에만 Image의 스프라이트를 갱신한다.
    private void UpdateImageSprite(){
        if(image.sprite != ItemData.ThumbnailSprite){
            image.sprite = ItemData.ThumbnailSprite;
        }
    }
    // 같은 오브젝트의 Image를 캐시한다.
    void Start(){
        image = GetComponent<Image>();
    }

    // 외부에서 바뀐 슬롯 데이터를 화면에 반영한다.
    void Update(){
        UpdateImageSprite();
    }
}
