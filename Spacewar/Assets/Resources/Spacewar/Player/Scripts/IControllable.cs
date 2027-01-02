using UnityEngine;

// 현재 조종 대상이 이동 입력을 받을 수 있음을 나타낸다.
public interface IMovable{
    // 정규화된 좌우·전후 입력을 받아 대상 고유의 이동 규칙을 적용한다.
    void Move(Vector2 movementInput);
}

// 커서가 가리키는 월드 좌표를 향해 회전하거나 조준할 수 있는 대상이다.
public interface IAimable{
    // 컨트롤러의 광선 검사로 구한 월드 좌표를 전달받는다.
    void Look(Vector3 targetPosition);
}

// 좌클릭을 누르는 동안 유지되는 동작의 시작과 종료를 구분한다.
public interface IPrimaryActions{
    // 발사 등 주 동작을 시작한다.
    void BeginPrimaryAction();
    // 입력 해제나 조종 대상 변경 시 진행 중인 동작을 종료한다.
    void EndPrimaryAction();
}