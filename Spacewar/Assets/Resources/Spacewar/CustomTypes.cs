using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 여러 시스템이 공유하는 좌표·아이템 데이터·전력 상태와 수치 비교 도우미를 모은다.
namespace CustomTypes
{
    // 맵 크기 등에 사용할 두 좌표를 담는 자료형이다. 현재 외부 공개 접근자는 정의되지 않았다.
    [System.Serializable]
    public class Coordinate2D{
        int x;
        int y;
        // 전달된 두 좌표를 저장한다.
        Coordinate2D(int x, int y){
            this.x = x;
            this.y = y;
        }
    }
    // 인벤토리와 아이템 프리팹, HUD가 공유하는 이름·ID·썸네일 데이터이다. ID 0은 빈 슬롯을 뜻한다.
    [System.Serializable]
    public class ItemData{
        
        public string Name;
        public int ID;
        public Sprite ThumbnailSprite;
        // 이 데이터 객체의 내용을 빈 아이템 상태로 초기화한다. 같은 객체를 참조하는 곳에도 반영된다.
        public void ClearItemData(){
            Name = "";
            ID = 0;
            ThumbnailSprite = null;
        }
        // 표시 이름, 조회용 ID, HUD 썸네일을 묶어 생성한다.
        public ItemData(string name, int id, Sprite thumbnailSprite){
            Name = name;
            ID = id;
            ThumbnailSprite = thumbnailSprite;
        }
    }

    // 전기기계의 작동상태를 지정하는 enum 입니다.
    // OFF는 꺼짐, IDLE은 대기, ACTIVE는 동작 상태를 나타낸다.
    public enum ElectricState{
        OFF,
        IDLE,
        ACTIVE
    }

    // 프로젝트에서 사용하는 실수 비교 보조 함수를 제공한다.
    public class MathExt{
        // 절대 오차 0.01과 값 크기의 0.1% 중 큰 기준보다 차이가 작으면 같은 값으로 취급한다.
        public static bool Approximately(float a, float b){
        return Mathf.Abs(b - a) < Mathf.Max(0.001f * Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)), 0.01f);
        }
    }
    
}
