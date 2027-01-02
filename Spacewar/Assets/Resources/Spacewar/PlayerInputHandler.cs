using UnityEngine;
using System;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MovementInput { get; private set; }
    public Vector3 MousePosition { get; private set; }

    public event Action InteractionRequested;
    public event Action InventoryRequested;
    public event Action CloseUIRequested;
    public event Action UseSelectedItemRequested;
    public event Action DropItemRequested;

    public event Action PrimaryActionStarted;
    public event Action PrimaryActionEnded;

    public event Action<int> SlotSelected;

    private void Update(){
        ReadMovementInput();
        ReadKeyboardInput();
        ReadMouseInput();
    }

    private void ReadMovementInput(){
        MovementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        MovementInput = Vector2.ClampMagnitude(
            MovementInput, 1f
        );
    }

    private void ReadKeyboardInput(){
        if(Input.GetKeyDown(KeyCode.E))
            InteractionRequested?.Invoke();
        if(Input.GetKeyDown(KeyCode.I))
            InventoryRequested?.Invoke();
        if(Input.GetKeyDown(KeyCode.Escape))
            CloseUIRequested?.Invoke();
        if(Input.GetKeyDown(KeyCode.F))
            UseSelectedItemRequested?.Invoke();
        if(Input.GetKeyDown(KeyCode.G))
            DropItemRequested?.Invoke();

        for(int i = 0; i < 10; i++){
            if(Input.GetKeyDown(KeyCode.Alpha0 + i))
                SlotSelected?.Invoke(i);
        }
    }

    private void ReadMouseInput(){
        MousePosition = Input.mousePosition;

        if(Input.GetMouseButtonDown(0))
            PrimaryActionStarted?.Invoke();
        
        if(Input.GetMouseButtonUp(0))
            PrimaryActionEnded?.Invoke();
    }

    private void OnDisable(){
        MovementInput = Vector2.zero;
    }
}
