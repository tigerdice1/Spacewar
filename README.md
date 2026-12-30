# Spacewar

## Unity 6에서 실행하기

이 브랜치는 `Debug_Test`의 [2024년 11월 2일 버전](https://github.com/tigerdice1/Spacewar/commit/143453f586ab52b7902f82c168efe9a15cf3e7f3)을 Unity **6000.6.3f1**로 옮긴 버전입니다.

1. Unity Hub에 이 저장소 안의 `Spacewar` 폴더를 추가합니다. `Assets`, `Packages`, `ProjectSettings`가 들어 있는 폴더입니다.
2. 에디터에서 `Assets/Resources/Scenes/MainMenu.unity`를 열고 Play를 누릅니다.
3. 호스트가 방을 만들면 `Room`에서 팀을 선택하고 `MP_TestingChamber`로 이동합니다. 온라인 플레이에는 Photon 연결이 필요합니다.

빌드에 포함된 씬 순서도 `MainMenu` → `Room` → `MP_TestingChamber`입니다. 플레이어와 UI는 방에 입장한 뒤 게임 맵에서 생성됩니다.

macOS와 Windows x64 빌드를 확인했습니다. 에디터에서는 Photon 오프라인 모드로 방 생성, 플레이어 생성, 발전기 작동을 확인했습니다. 여러 기기의 온라인 동기화는 별도 검증이 필요합니다.

# 코딩규칙
# 함수작성시 K&R 방식으로 작성하고 명명은 PascalCase를 따름.
# 함수 프로퍼티는 PascalCase 를 따르고 참조할 변수명과 동일하게 명명.
# 외부에서 읽기 / 쓰기 전용일 경우 앞에 Get/Set 을 넣어 구분
# 클래스 변수는 camelCase로 작성하고 변수명 가장 앞에 언더바(_)를 붙여 구분
# Test
