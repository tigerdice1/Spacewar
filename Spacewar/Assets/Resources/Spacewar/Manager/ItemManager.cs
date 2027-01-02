using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 아이템 ID를 Resources 프리팹에 매핑하고 로컬 아이템 생성·드롭 기능을 제공한다.
public class ItemManager : MonoBehaviour
{
    // 인스펙터 목록은 보존되어 있으나 현재 ID 조회는 ItemPrefabPathList의 Resources 경로를 사용한다.
    public List<GameObject> ItemList = new List<GameObject>();
    public List<string> ItemPrefabPathList = new List<string>();
    private static ItemManager _instance;
    // 게임 씬에 등록된 아이템 매니저를 반환한다.
    public static ItemManager Instance(){
        return _instance;
    }

    // 현재 지원하는 드라이버와 렌치의 Resources 경로를 목록에 추가한다.
    public void InitializeItemList(){
        ItemPrefabPathList.Add(PrefabPath.DriverPrefabPath);
        ItemPrefabPathList.Add(PrefabPath.WrenchPrefabPath);
    }
    // 경로 목록의 프리팹을 읽어 PickableItem.ItemInfo.ID가 일치하는 프리팹을 찾는다.
    public GameObject FindItemByID(int id){
        foreach(string path in ItemPrefabPathList){
            GameObject itemPreload = Resources.Load<GameObject>(path);
            if(id == itemPreload.GetComponent<PickableItem>().ItemInfo.ID) return itemPreload;
        }
        return null;
    }
    // 같은 ID 조회를 수행하되 프리팹 대신 Resources 경로를 반환한다.
    public string FindItemPathByID(int id){
        foreach(string path in ItemPrefabPathList){
            GameObject itemPreload = Resources.Load<GameObject>(path);
            if(id == itemPreload.GetComponent<PickableItem>().ItemInfo.ID) return path;
        }
        Debug.Log("couldn't find item");
        return null;
    }
    // ID에 해당하는 프리팹을 지정 위치·방향으로 생성한다. 호출자는 유효한 아이템 ID를 전달해야 한다.
    public Transform InstantiateItem(int id, Vector3 position, Quaternion rotation){
        GameObject prefab = FindItemByID(id);
        return Instantiate(prefab, position, rotation).transform;
    }
    // 슬롯의 아이템을 플레이어 위치에 생성한 뒤 슬롯 데이터를 비운다. 현재 G키 입력 경로와는 미연결이다.
    public void DropItem(Transform transform, int inventoryIndex, PlayerBase itemUser){
        var player = transform.gameObject.GetComponent<PlayerBase>();
        if(player != null){
            CustomTypes.ItemData itemToDrop = player.Inventory[inventoryIndex];
            if(itemToDrop.ID != 0){
                InstantiateItem(itemToDrop.ID, transform.position, transform.rotation);
                itemToDrop.ClearItemData();
            }
        }
        
    }

    // 씬의 대표 아이템 매니저 참조를 등록한다.
    void Awake(){
    if(_instance == null){
        _instance = this;
        }
    }
    // 아이템 조회에 사용할 경로 목록을 준비한다.
    void Start(){
        InitializeItemList();
    }

    // 프레임 단위 아이템 처리의 빈 확장 지점이다.
    void Update()
    {
        
    }
}
