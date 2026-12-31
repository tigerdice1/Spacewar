using UnityEngine;

public interface IMovable{
    void Move(Vector2 movementInput);
}

public interface IAimable{
    void Look(Vector3 targetPosition);
}

public interface IPrimaryActions{
    void BeginPrimaryAction();
    void EndPrimaryAction();
}