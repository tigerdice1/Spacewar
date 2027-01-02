using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Driver : PickableItem
{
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
