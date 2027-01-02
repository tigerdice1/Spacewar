using PlayerInven.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Legacy 인벤토리에 들어갈 아이템 에셋과 수량을 가진 월드 오브젝트입니다.
// HUD 씬의 PickUpSystem이 처리하며 현재 PickableItem 경로와는 별개입니다.
public class FieldItem : MonoBehaviour
{
    [SerializeField]
    // 습득할 때 Inventory에 추가할 공통 아이템 에셋입니다.
    private Item _invenItem;

    public Item InvenItem{
        get => _invenItem;
        set => _invenItem = value;
    }

    [SerializeField]
    private int _quantity;

    public int Quantity{
        get =>_quantity;
        set =>_quantity= value;
    }

    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    // 습득 후 크기가 0까지 줄어드는 연출 시간(초)입니다.
    private float _duration = 0.3f;
    
    // 현재 시작 시 실행되는 처리는 없습니다. 이미지 자동 지정 코드는 주석 상태입니다.
    private void Start(){
        //GetComponent<SpriteRenderer>().sprite = _invenItem.ItemImage;
    }

    // 습득 완료 후 충돌을 먼저 막아 중복 습득을 방지하고 제거 연출을 시작합니다.
    public void DestroyItem(){
        GetComponent<Collider>().enabled = false;
        StartCoroutine(AnimateItemPickup());
    }

    // 오디오를 재생하고 크기를 서서히 줄인 뒤 오브젝트를 제거합니다.
    private IEnumerator AnimateItemPickup(){
        _audioSource.Play();
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;
        float currentTime =0;
        while(currentTime < _duration){
            currentTime += Time.deltaTime;
            transform.localScale =Vector3.Lerp(startScale,endScale,currentTime /_duration);
            yield return null;
        }
        transform.localScale = endScale;
        Destroy(gameObject);
    }

}
