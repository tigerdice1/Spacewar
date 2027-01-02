using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 첫 렌더링 후 화면 지우기를 끄는 별도 카메라 효과용 컴포넌트이다. 승무원 카메라 추적과는 별개이다.
public class CameraDontClear : MonoBehaviour
{
    [SerializeField]
    private Camera _camera;

    // 카메라 참조가 비어 있으면 같은 오브젝트에서 찾고 첫 화면을 지울 상태로 초기화한다.
    void Awake()
    {
        if (_camera == null){
            _camera = GetComponent<Camera>();
        }
        Initialize();
    }
    // 첫 렌더링에서 배경색으로 화면을 지우도록 설정한다.
    public void Initialize()
    {
        _camera.clearFlags = CameraClearFlags.Color;
    }
    // 렌더링이 끝나면 다음 프레임부터 기존 화면을 지우지 않도록 전환한다.
    void OnPostRender()
    {
        _camera.clearFlags = CameraClearFlags.Nothing;
    }
}
