using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public List<GameObject> ItemList = new List<GameObject>();
    public List<string> ItemPrefabPathList = new List<string>();
    private static ItemManager _instance;
    public static ItemManager Instance(){
        return _instance;
    }

    public void InitializeItemList(){
        ItemPrefabPathList.Add(PrefabPath.DriverPrefabPath);
        ItemPrefabPathList.Add(PrefabPath.WrenchPrefabPath);
    }
    public GameObject FindItemByID(int id){
        foreach(string path in ItemPrefabPathList){
            GameObject itemPreload = Resources.Load<GameObject>(path);
            if(id == itemPreload.GetComponent<PickableItem>().ItemInfo.ID) return itemPreload;
        }
        return null;
    }
    public string FindItemPathByID(int id){
        foreach(string path in ItemPrefabPathList){
            GameObject itemPreload = Resources.Load<GameObject>(path);
            if(id == itemPreload.GetComponent<PickableItem>().ItemInfo.ID) return path;
        }
        Debug.Log("couldn't find item");
        return null;
    }
    public Transform InstantiateItem(int id, Vector3 position, Quaternion rotation){
        GameObject prefab = FindItemByID(id);
        return Instantiate(prefab, position, rotation).transform;
    }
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

    void Awake(){
    if(_instance == null){
        _instance = this;
        }
    }
    // Start is called before the first frame update
    void Start(){
        InitializeItemList();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
