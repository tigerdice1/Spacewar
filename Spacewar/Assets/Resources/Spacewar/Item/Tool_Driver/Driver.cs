using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// PickableItem을 상속하는 드라이버 도구. 콘솔·분전함을 대상으로 하는 사용 동작의 뼈대다.
public class Driver : PickableItem
{
    // 사용자와 대상 컴포넌트만 찾는다. 실제 수리 및 StartRepair/StopRepair 호출은 아직 구현되지 않았다.
    public override void UseItem(Transform ownPlayer, Transform targetTransform){
        var controlPanel = targetTransform.gameObject.GetComponent<ControlPanel>();
        var junction = targetTransform.gameObject.GetComponent<Junction>();
        var player = ownPlayer.gameObject.GetComponent<PlayerBase>();
        if(player != null){
            if(controlPanel!= null){
            }
            else if(junction!= null){
            }
        }
    }
}
