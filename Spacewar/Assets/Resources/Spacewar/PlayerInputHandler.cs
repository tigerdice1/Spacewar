using UnityEngine;
using System;

// 기존 Unity Input Manager에서 입력을 읽고 값 또는 이벤트로 전달한다. 이동·아이템 사용 자체는 실행하지 않는다.
public class PlayerInputHandler : MonoBehaviour
{
    // PlayerController가 물리 갱신마다 읽는 정규화 이동 입력과 화면 기준 커서 위치이다.
    public Vector2 MovementInput { get; private set; }
    public Vector3 MousePosition { get; private set; }

    // E·I·Esc·F·G 입력 의도이다. 현재 InventoryRequested와 DropItemRequested에는 소비자가 연결되지 않았다.
    public event Action InteractionRequested;
    public event Action InventoryRequested;
    public event Action CloseUIRequested;
    public event Action UseSelectedItemRequested;
    public event Action DropItemRequested;

    // 마우스를 누름과 뗌으로 나눠 포탑 연사 같은 지속 동작을 제어한다.
    public event Action PrimaryActionStarted;
    public event Action PrimaryActionEnded;

    // 숫자키 1~9, 0을 실제 슬롯 인덱스 0~9로 변환해 전달한다. 슬롯 사용이나 HUD 선택 표시는 직접 변경하지 않는다.
    public event Action<int> SlotSelected;

    // 프레임마다 이동값, 키보드 단발 입력, 마우스 상태를 순서대로 수집한다.
    private void Update(){
        ReadMovementInput();
        ReadKeyboardInput();
        ReadMouseInput();
    }

    // 축 값을 대각선에서도 길이 1 이하로 제한해 이동 속도 증가를 막는다.
    private void ReadMovementInput(){
        MovementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        MovementInput = Vector2.ClampMagnitude(
            MovementInput, 1f
        );
    }

    // 키를 누른 프레임에만 해당 의도를 발행한다. 동작 연결은 구독한 컨트롤러가 담당한다.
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

        for (int numberKey = 0; numberKey < 10; numberKey++) {
            if (Input.GetKeyDown(KeyCode.Alpha0 + numberKey)) {
                int slotIndex = (numberKey + 9) % 10;
                SlotSelected?.Invoke(slotIndex);
            }
        }
    }

    // 커서 위치를 저장하고 좌클릭 시작·종료 이벤트를 발행한다.
    private void ReadMouseInput(){
        MousePosition = Input.mousePosition;

        if(Input.GetMouseButtonDown(0))
            PrimaryActionStarted?.Invoke();
        
        if(Input.GetMouseButtonUp(0))
            PrimaryActionEnded?.Invoke();
    }

    // 입력이 비활성화된 뒤 마지막 이동값이 계속 사용되지 않도록 초기화한다.
    private void OnDisable(){
        MovementInput = Vector2.zero;
    }
}
