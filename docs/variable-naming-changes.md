# 변수명 정리 및 연결 보존 검증

2027-01-02 · Unity 6000.6.3f1

추천한 변수명을 중심으로 C# 10개 파일을 정리했다. 기존 한글 주석은 유지하고 이름과 슬롯 인덱스 의미에 해당하는 설명을 갱신했다.

## 주요 변경

| 대상 | 이전 이름 | 현재 이름 |
| --- | --- | --- |
| PlayerController | `_ready` | `_isLocalControlActive` |
| PlayerController | `_subscribed` | `_hasEventSubscriptions` |
| PlayerController | `_initialized` | `_isInitialized` |
| PlayerController | `_primaryHeld` | `_isPrimaryActionActive` |
| ShipBase | `Throttle` | `_throttlePercent` / 읽기 접근자 `GetThrottlePercent` |
| ShipBase | `MaxVelocity` | `_maxSpeed` / 읽기 접근자 `GetMaxSpeed` |
| Turret | `TurretRotationSpeed` | `_rotationBlendFactor` / 읽기 접근자 `GetRotationBlendFactor` |
| UI_MainShip | `Throttle` | `_throttlePercent` |
| UI_Player | `OwnController` | `_ownerController` / 프로퍼티 `OwnerController` |
| UI_Player | `InventoryPicker` | `_slotSelectionIndicator` |
| UI_Player | `InventorySlotList` | `_inventorySlots` |
| UI_Player | `PlayerUI` | `_playerUiRoot` |
| UI_Player | `clickedObject` | `_clickedObject` |
| UI_Player | `_ownPlayer` | `_ownedPlayer` |
| UI_Player | `_inventory` | `_inventoryRoot` |
| ItemData 생성자 매개변수 | `Name`, `ID`, `ThumbnailSprite` | `name`, `id`, `thumbnailSprite` |

`GameManager`의 HUD 연결은 `OwnerController`를 사용한다. `UIManager`는 HUD의 선택 표시를 직접 조작하던 코드 대신 `MoveInventoryPicker(0)`으로 첫 슬롯을 선택한다.

## 슬롯 인덱스 계약

`PlayerInputHandler.SlotSelected`, `PlayerController.SelectedSlotIndex`, `SelectedItemUseRequested`, `UI_Player.MoveInventoryPicker`는 모두 **0부터 시작하는 실제 슬롯 인덱스**를 사용한다.

숫자키 변환은 입력 처리기에서 한 번 수행한다: `1 → 0`, `2 → 1`, …, `9 → 8`, `0 → 9`.

인벤토리 열기·줍기·장착·실제 아이템 사용 기능을 추가한 변경은 아니다.

## 씬·프리팹 보존

- 이름을 변경한 직렬화 필드에는 `SerializeField`와 이전 이름의 `FormerlySerializedAs`를 적용했다.
- 기존 전력 필드 `_powerIdle`, `_powerActive`의 누락된 별칭도 각각 `_idlePowerConsumption`, `_activePowerConsumption`에 복구했다. 콘솔 프리팹에 저장된 대기/활성 소비량 `500/1000`이 읽힌다.
- `Transform.Find`에 사용하는 `PlayerUI`, `Inventory`, `InventoryPicker` 문자열과 하이어라키 이름을 유지했다.
- 버튼 이벤트 메서드명, 에셋 경로, `.meta` GUID를 변경하지 않았다.
- 작업 전후 해시 비교에서 기존 비-C# 자산 527개가 동일했다. 씬·프리팹 파일도 저장하지 않았다.

## 검증 결과

- Unity에서 씬 **7개**, 프리팹 **28개**를 읽어 검사했다.
- 직렬화 이전 이름 연결 **13개**를 확인했다.
- 원본 YAML 값·참조 **27건**, 프리팹 상속 값 **17건**, 총 **44건**이 일치했다.
- 함선 최대 속력 `100`, 스로틀 `0`, 포탑 보간 비율 `0.1`, HUD 루트·선택 표시 참조가 유지됐다.
- 기본 게임 씬 `MP_TestingChamber`를 직접 Play 모드로 실행했다. 플레이어·컨트롤러·HUD 각 1개, 인벤토리 UI 슬롯 10개와 HUD 소유자 연결을 확인했다.
- 실제 키 입력 `9 → 1 → 0`에서 선택 인덱스가 `8 → 0 → 9`로 변경됐다. 이어서 F키 사용 요청이 인덱스 `9`를 전달했다.
- W키 이동을 확인했고 검증 구간에서 런타임 예외가 없었다.
- 게임 코드 컴파일 오류 **0개**, 기존 경고 **12개**이며 새 게임 코드 경고는 없다. `git diff --check`가 통과했다.
- 임시 검증 스크립트와 생성된 메타파일을 제거한 뒤 Unity 재로드를 완료했다. 작업 시작 시 열려 있던 `MP_TestingChamber` 편집 상태로 복귀했다.

기존 온도계 Missing Script와 개발용 씬의 기존 누락 자산은 이번 이름 변경의 수정 범위에 포함하지 않았다. 메인메뉴부터의 진입 전체와 전투·인벤토리 전체 기능을 이번 검증에서 다시 실행한 것은 아니다.
