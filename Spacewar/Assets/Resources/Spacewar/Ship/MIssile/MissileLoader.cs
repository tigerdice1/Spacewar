using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 미사일 장전 센서용 뼈대. 현재 씬·프리팹에 직접 부착된 참조와 장전 동작은 없다.
public class MissileLoader : MonoBehaviour
{
    // 시작 시 장전기 초기화는 아직 구현되지 않았다.
    void Start()
    {
        
    }

    // 프레임별 장전 진행 처리는 아직 구현되지 않았다.
    void Update()
    {
        
    }

    // 물체 진입 시 MissileRoom에 장전을 요청할 자리이며 현재 구현은 비어 있다.
    private void OnTriggerEnter(Collider other) {
        
    }
}
