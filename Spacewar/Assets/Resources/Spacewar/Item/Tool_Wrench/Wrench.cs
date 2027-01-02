using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// PickableItem을 상속하는 렌치 도구. 발전기를 대상으로 하는 사용 동작의 뼈대다.
public class Wrench : PickableItem
{
    // 사용자와 발전기 컴포넌트만 찾는다. 실제 수리 및 StartRepair/StopRepair 호출은 아직 구현되지 않았다.
    public override void UseItem(Transform ownPlayer, Transform targetTransform){
        var powerGenerator = targetTransform.gameObject.GetComponent<PowerGenerator>();
        var player = ownPlayer.gameObject.GetComponent<PlayerBase>();
        if(player != null){
            if(powerGenerator!= null){
            }
        }
        
    }
}
