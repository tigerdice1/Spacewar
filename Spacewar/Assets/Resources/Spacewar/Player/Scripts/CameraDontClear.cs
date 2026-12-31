using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraDontClear : MonoBehaviour
{
    [SerializeField]
    private Camera _camera;

    void Awake()
    {
        if (_camera == null){
            _camera = GetComponent<Camera>();
        }
        Initialize();
    }
    public void Initialize()
    {
        _camera.clearFlags = CameraClearFlags.Color;
    }
    void OnPostRender()
    {
        _camera.clearFlags = CameraClearFlags.Nothing;
    }
}
