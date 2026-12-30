# Spacewar 협업 가이드

새 스크립트와 프리팹을 만들거나 기존 기능을 수정할 때 적용하는 C# 코딩 규칙과 Unity 하이어라키 작명 기준입니다. 기존 자산은 해당 기능을 작업할 때 참조를 확인하며 정리합니다. 아래 변경 예시는 권장 이름이며 브랜치마다 실제 이름이 다를 수 있습니다.

**이름을 바꾸기 전에 먼저 참조를 확인합니다.** 예를 들어 발전기 온도계의 오타를 고칠 때는 같은 이름으로 오브젝트를 찾는 코드부터 인스펙터 참조로 바꿉니다.

## 1. C# 코딩 규칙

| 대상 | 규칙 | Spacewar 예시 |
| --- | --- | --- |
| 클래스·구조체·열거형 | 역할을 나타내는 명사, `PascalCase` | `PowerGenerator`, `CrewState`, `ElectricState` |
| 인터페이스 | `I`로 시작하는 `PascalCase` | `IControllable`, `IRepairable` |
| 메서드 | 동사로 시작하고 대상이나 결과를 명시 | `CalculateTotalPowerConsumption()`, `SendDemandToGenerator()` |
| 필드 | `_camelCase` | `_currentFuel`, `_connectedJunction` |
| 프로퍼티 | 대응하는 필드와 같은 단어를 사용해 `PascalCase`로 표기 | `_targetObject` → `TargetObject` |
| 매개변수·지역 변수 | `camelCase` | `powerUsage`, `targetLoad` |
| 상수·열거형 값 | `PascalCase` | `MaxCrewPerShip`, `Overheated` |
| 참·거짓 값 | `Is`, `Has`, `Can` 등으로 조건을 표현 | `IsPowered`, `_hasFuel`, `CanRepair()` |
| 이벤트·처리 메서드 | 발생한 일과 처리하는 동작을 구분 | `PowerStateChanged` → `OnPowerStateChanged()` |

- 외부에 읽기 또는 쓰기 한쪽만 제공하는 접근자에는 기존 규칙대로 `Get` 또는 `Set`을 붙입니다. 예를 들어 `GetAngularSpeed`는 값을 읽고 `SetGeneratorState(bool isOn)`은 상태를 바꿉니다.
- 스크립트 파일명과 컴포넌트 클래스명을 맞춥니다. 예를 들어 `GeneratorPanel.cs`에는 `GeneratorPanel`을 둡니다.
- 값의 단위나 범위가 모호하면 이름에 표시합니다. `loadPercent`는 0~120, `fuelRatio`는 0~1, `cooldownSeconds`는 초 단위입니다.
- 공백 4칸으로 들여쓰고 메서드와 제어문의 여는 중괄호는 같은 줄에 둡니다(K&R). 지역 변수에는 타입을 명시합니다.

### 전력 수요와 공급을 구분하는 예

`Junction`은 연결된 장치의 소비 전력을 합산해 `SendDemandToGenerator()`로 전달합니다. `PowerGenerator`는 `UpdateLoadFromDemand()`에서 부하율을 갱신합니다. 장치에 전원 상태를 반영하는 작업은 `UpdateConsumerPowerStates()`로 구분합니다.

아래는 목표 부하율 계산만 떼어 낸 예입니다. 최대 출력이 1,000일 때 수요가 500이면 50%, 1,300이면 상한인 120%를 반환합니다. 실제 출력이 목표에 도달하는 속도는 발전기에서 별도로 처리합니다.

```csharp
using UnityEngine;

public static class GeneratorLoad {
    private const float MaxLoadPercent = 120f;

    public static float CalculateTargetLoadPercent(float powerDemand, float maxPower) {
        if (maxPower <= 0f) {
            return 0f;
        }

        float loadPercent = powerDemand / maxPower * 100f;
        return Mathf.Clamp(loadPercent, 0f, MaxLoadPercent);
    }
}
```

> **자동 서식 주의**
> 현재 [C# 편집기 설정](Spacewar/.editorconfig)의 `csharp_new_line_before_open_brace = all`은 여는 중괄호를 다음 줄로 옮길 수 있습니다. 자동 서식 적용 후 변경 내역을 살펴보고 작업과 무관한 파일 전체의 서식 변경은 제외합니다.

## 2. Unity 하이어라키 작명

오브젝트 이름은 영문 `PascalCase`로 씁니다. 부모 이름에서 기능을 알 수 있으면 자식에는 역할만 적습니다. 같은 부모 아래에서 용도가 다른 오브젝트는 이름만 보고 구분할 수 있어야 합니다.

| 대상 | 이름을 정하는 기준 | 권장 예시 |
| --- | --- | --- |
| 캔버스·패널·대화창 | 표시 영역과 용도 | `PlayerHudCanvas`, `GeneratorPanel`, `QuitConfirmDialog` |
| 버튼 | 누르면 실행할 동작 + `Button` | `CreateRoomButton`, `StartMatchButton` |
| 토글·입력창 | 제어할 상태나 입력값 + 컴포넌트 종류 | `PowerToggle`, `RoomNameInputField` |
| 텍스트·이미지·아이콘 | 표시할 정보 + 역할 | `VelocityText`, `LogoImage`, `LowFuelIcon` |
| 계기판·막대 | 물리량 + 표시 방식 | `LoadGauge`, `TemperatureGauge`, `FuelBar` |
| 목록·목록 항목 | 목록은 `List`, 한 행은 `ListItem`으로 구분 | `RoomList`, `RoomListItem`, `Team1PlayerList` |
| 함내 설비·조작석 | 장치 또는 담당 기능 | `PowerGenerator`, `JunctionBox`, `HelmConsole`, `TurretConsole` |
| 발사 위치·반복 배치 | 방향이나 구역으로 구분하고 필요하면 두 자리 번호 사용 | `LeftMuzzle`, `RightMuzzle`, `Turret01`, `Turret02` |

### 발전기 패널 배치 예시

- `ShipConsoleCanvas`
  - `GeneratorPanel`
    - `Background`
    - `PowerToggle`
    - `LoadGauge`
      - `Needle`
    - `TemperatureGauge`
      - `Needle`
    - `FuelBar`
      - `Fill`
    - `WarningPanel`
      - `OverheatIcon`
      - `LowFuelIcon`

두 계기판의 `Needle`은 각각 자기 계기판에서 참조합니다. 함내에서 승무원이 다가가는 조작석은 `HelmConsole`, 조작할 때 열리는 화면은 `HelmPanel`로 구분합니다.

### 기존 이름을 정리할 때

| 기존 이름 | 권장 이름 | 이유 |
| --- | --- | --- |
| `HostGamebtn_Start` | `CreateRoomButton` | 방을 만드는 동작 |
| `HostGameStart_Btn` | `StartMatchButton` | 대기실에서 게임을 시작하는 동작 |
| `HostGameQuit_Btn` | `LeaveRoomButton` | 참가자도 사용하는 퇴장 버튼 |
| `Generator_UI_Button` | `PowerToggle` | 실제 컴포넌트가 전원 토글 |
| `Generator_UI_Temperture` | `TemperatureGauge` | 철자를 고치고 부모와 중복되는 이름을 생략 |
| `Generator_UI_Temperture Needle` | `Needle` | 부모 계기판이 측정 대상을 설명 |
| `Team1 Content` | `Team1PlayerList` | 1팀 승무원 목록임을 표시 |
| `ControlPanel_Turret` | `TurretConsole` | 포탑을 조작하는 함내 설비 |
| `BulletSpawn`, `BulletSpawn (1)` | `RightMuzzle`, `LeftMuzzle` | 실제 포신의 방향을 확인해 구분 |

컴포넌트 이름도 같은 기준으로 정합니다. 예를 들어 `UI_PowerGenerator`는 `GeneratorPanel`, `UI_MainShip`은 `HelmPanel`로 정리할 수 있습니다. 부하계와 온도계가 같은 표시 방식을 사용한다면 오브젝트 이름은 `LoadGauge`와 `TemperatureGauge`로 구분하고 표시 코드는 `RadialGauge` 하나로 공유합니다.

## 3. UI 연결과 이름 변경 순서

1. **사용처를 찾습니다.** 기존 이름을 코드와 씬, 프리팹에서 검색합니다. `Transform.Find`, `GetChild`, 이름 비교, `Resources.Load` 경로, 애니메이션 경로와 버튼 이벤트를 함께 확인합니다.
2. **고정된 UI를 직접 연결합니다.** 예를 들어 `[SerializeField] private Toggle _powerToggle;`을 선언하고 인스펙터에서 해당 패널의 토글을 연결합니다. 연결을 확인한 뒤 `Awake()`에서 이름으로 다시 할당하는 코드를 제거합니다. 실행 중에 만드는 목록 행에는 생성할 때 데이터를 전달합니다.
3. **이름과 참조를 함께 변경합니다.** 직렬화된 C# 필드의 이름을 바꿀 때는 필요에 따라 `UnityEngine.Serialization`의 `[FormerlySerializedAs("_oldName")]`에 이전 필드명을 기록합니다. 오브젝트 이름과 문자열 경로는 별도로 수정합니다. 에셋을 이동하거나 이름을 바꿀 때는 기존 `.meta` 파일도 함께 유지합니다.
4. **입력과 표시를 확인합니다.** UI에서 보낸 전원 변경 요청과 실제 발전기 상태를 구분합니다. 연료가 떨어지거나 다른 승무원이 전원을 끈 경우에도 스위치와 표시등이 함께 바뀌어야 합니다.

## 4. 리뷰 체크리스트

작업에 해당하는 항목을 확인하고, 리뷰할 때는 테스트한 씬과 확인 결과를 남깁니다.

- [ ] 스크립트 파일명과 컴포넌트 이름이 같고 메서드의 역할과 단위가 명확합니다.
- [ ] 씬과 프리팹을 다시 열어 `Missing Script`, 끊어진 인스펙터 참조, 누락되거나 중복된 이벤트가 없는지 확인했습니다.
- [ ] 같은 패널을 두 개 배치해도 각 패널이 자기 장치의 값만 표시합니다.
- [ ] 숨긴 패널이 클릭을 막지 않고 UI 조작이 포탑 발사로 이어지지 않습니다.
- [ ] 화면 크기를 바꾸어도 체력바와 조작 버튼이 화면 안에 있습니다.
- [ ] 공유 장치를 바꿨다면 두 클라이언트에서 전원 차단과 복구 결과가 일치하는지 확인했습니다.
- [ ] 변경 내역에 작업과 무관한 씬 저장, 프리팹 변경, 일괄 서식 변경이 없습니다.

## 참고 자료

- [Unity 직렬화 필드와 SerializeField](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SerializeField.html)
- [Unity 필드 이름 변경과 FormerlySerializedAs](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Serialization.FormerlySerializedAsAttribute.html)
- [Unity Resources.Load 경로](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Resources.Load.html)
