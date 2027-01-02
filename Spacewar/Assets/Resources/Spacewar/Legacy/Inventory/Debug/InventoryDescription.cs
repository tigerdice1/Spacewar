using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerInven.UI
{
    // Legacy 인벤토리에서 선택한 아이템의 제목과 설명 텍스트를 표시합니다.
    public class InventoryDescription : MonoBehaviour
    {
        //[SerializeField]
        //private Image _itemImage;
        [SerializeField]
        private TMP_Text _title;
        [SerializeField]
        private TMP_Text _description;

        // 처음에는 선택한 아이템이 없으므로 설명을 비웁니다.
        public void Awake()
        {
            ResetDescription();
        }

        // 제목과 본문을 빈 문자열로 되돌립니다.
        public void ResetDescription(){
            //this._itemImage.gameObject.SetActive(false);
            this._title.text = "";
            this._description.text = "";
        }

        // 선택한 이름과 설명을 표시합니다. sprite 인수의 이미지 반영 코드는 현재 주석 상태입니다.
        public void SetDescription(Sprite sprite, string itemName,
            string itemDescription){
                //this._itemImage.gameObject.SetActive(true);
            //this._itemImage.sprite =sprite;
                this._title.text = itemName;
                this._description.text = itemDescription;
            }

    }
}