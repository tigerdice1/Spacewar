# Spacewar

## Unity 6에서 실행하기

1. Unity Hub에서 **Add → Add project from disk**를 선택합니다.
2. 저장소 안에서 `Assets`, `Packages`, `ProjectSettings`가 들어 있는 `Spacewar` 폴더를 엽니다.
3. Unity **6000.6.3f1**으로 열고 처음 실행할 때 패키지 설치가 끝날 때까지 기다립니다.
4. `Assets/Scenes/SampleScene.unity`를 열고 Play를 누릅니다. 이동은 WASD, 방향 전환은 마우스, 콘솔 상호작용은 E입니다.

기존 Built-in Render Pipeline과 Input Manager를 사용합니다. TextMesh Pro는 uGUI 패키지에 포함되어 있습니다.

| 씬 | 용도 | 기본 빌드 |
| --- | --- | --- |
| `SampleScene` | 플레이어, 함선, 발전기 콘솔 | 포함 |
| `HUD` | 인벤토리, 체력 표시, 시야 효과 | 제외 |
| `Test` | 발전기 UI와 양쪽 문 전원 연결 | 제외 |

# 코딩규칙
# 함수작성시 K&R 방식으로 작성하고 명명은 PascalCase를 따름.
# 함수 프로퍼티는 PascalCase 를 따르고 참조할 변수명과 동일하게 명명.
# 외부에서 읽기 / 쓰기 전용일 경우 앞에 Get/Set 을 넣어 구분
# 클래스 변수는 camelCase로 작성하고 변수명 가장 앞에 언더바(_)를 붙여 구분
# Test
