using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 방 목록의 한 행에 이름과 인원을 표시하고 선택한 방 이름을 보관한다.
/// 현재 목록 조회와 실제 네트워크 접속은 연결되어 있지 않다.
/// </summary>
public class RoomListItem : MonoBehaviour
{
    // 방 식별용 이름과 목록 프리팹에서 연결하는 표시 텍스트다.
    public string _roomName;
    public TextMeshProUGUI _roomInfo;

    // 이전 클릭 알림용 델리게이트다. 현재 OnClick에서는 호출하지 않는다.
    public Action<string> onDelegate;

    // 외부에서 전달한 방 정보로 이름(현재 인원/최대 인원) 문구를 구성한다.
    public void SetInfo(string roomName, int currPlayer, int maxPlayer){
        _roomName = roomName;
        _roomInfo.text = roomName + '(' + currPlayer + '/' + maxPlayer +')';
    }
    // 선택만 기록한다. 이 메서드 자체가 해당 방에 접속하지는 않는다.
    public void OnClick() {
        NetworkManager.Instance().SelectedRoomName = _roomName;
        ////InputRoomName 찾아오기
        //GameObject go =GameObject.Find("InputRoomName");
        ////찾아온 게임오브젝트에서 InputField 컴포넌트 가져오기
        //InputField inputField = go.GetComponent<InputField>();
        ////가져온 컴포넌트에서 text 값을 나의 이름으로 셋팅하기
        //inputField.text = name;
    }
}
