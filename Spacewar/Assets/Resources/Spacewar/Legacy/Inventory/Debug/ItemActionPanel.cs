using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerInven.UI
{
    // Legacy 인벤토리 아이템에 실행할 동작 버튼을 동적으로 구성합니다.
    public class ItemActionPanel : MonoBehaviour
    {
        [SerializeField]
        // Button과 자식 TMP_Text가 있는 동작 버튼 프리팹입니다.
        private GameObject _btnPrefab;

        // 버튼을 생성하고 전달받은 동작과 표시 이름을 연결합니다.
        public void AddBtn(string name,Action onClickAction){
            GameObject btn = Instantiate(_btnPrefab,transform);
            btn.GetComponent<Button>().onClick.AddListener(()=> onClickAction());
            btn.GetComponentInChildren<TMPro.TMP_Text>().text = name;
        }
    

        // 패널을 열 때 이전 버튼을 제거하므로 새 동작 버튼은 이후에 추가해야 합니다.
        public void Toggle(bool val){
            if(val){
                RemoveOldBtn();
            }
            gameObject.SetActive(val);
        }

        // 이전 아이템에 대해 만들어 둔 자식 버튼들을 제거합니다.
        public void RemoveOldBtn(){
            foreach(Transform transformChildObj in transform){
                Destroy(transformChildObj.gameObject);
            }
        }
    }
    
}