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

## 협업 가이드

[C# 코딩 규칙과 Unity 하이어라키 작명 가이드](CONTRIBUTING.md)에서 스크립트와 UI 이름을 정하는 방법, 발전기 패널 구성 예시, 이름 변경 시 확인할 항목을 볼 수 있습니다.

- 메서드와 프로퍼티는 `PascalCase`, 필드는 `_camelCase`로 씁니다. 외부 읽기·쓰기 전용 접근자는 `Get`과 `Set`으로 구분합니다.
- 메서드와 제어문은 K&R 방식으로 작성합니다. 들여쓰기는 공백 4칸을 사용합니다.
- 오브젝트 이름은 역할이 드러나게 짓습니다. 방을 만드는 버튼은 `CreateRoomButton`, 대기실에서 게임을 시작하는 버튼은 `StartMatchButton`입니다.
