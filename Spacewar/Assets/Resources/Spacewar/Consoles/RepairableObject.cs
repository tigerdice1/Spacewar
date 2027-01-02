using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ControlPanel·Junction·PowerGenerator가 공유하는 장치 참조, 내구도, 수리·마모 동작의 부모 클래스.
public class RepairableObject : MonoBehaviour
{
    #region Protected Variables
    [SerializeField]
    // 인스펙터로 연결하는 소유 함선. 이 부모 클래스에서는 직접 조작하지 않는다.
    protected MainShip _ownerShip;
    [SerializeField]
    // 콘솔이 제어할 대상. ControlPanel의 ControlTarget을 통해 컨트롤러에 전달된다.
    protected GameObject _objectToControl;
    [SerializeField]
    // 장치별 화면 참조. 발전기는 이 화면의 CanvasGroup을 열고 닫는다.
    protected UI_Base _consoleUI;
    protected Coroutine _repairCoroutine;
    protected float _durability = 100f;
    protected bool _isInteractive = true;
    protected bool _soloUseOnly = true;
    #endregion Protected Variables

    // 자식 장치와 외부 제어 코드가 연결된 UI를 조회한다.
    public UI_Base ConsoleUI{
        get{return _consoleUI;}
    }
    // 장치별 초기화를 위한 확장 지점. 부모의 기본 구현은 비어 있다.
    protected virtual void Initialize(){
    }
    // 매 프레임 내구도를 100 쪽으로 보간하고 충분히 가까워지면 수리를 마친다.
    protected IEnumerator RepairOverTime(float repairSkill){
        while (!CustomTypes.MathExt.Approximately(_durability, 100f)){
            _durability = Mathf.Lerp(_durability, 100f, Time.deltaTime * repairSkill);
            yield return null;
        }
        _durability = 100f;        
    }
    // 수리 코루틴을 시작한다. 현재 Driver·Wrench의 사용 코드에서는 아직 호출하지 않는다.
    public void StartRepair(float repairSkill){
        _repairCoroutine = StartCoroutine(RepairOverTime(repairSkill));
    }
    // 진행 중인 수리 코루틴이 있으면 중단한다.
    public void StopRepair(){
        if(_repairCoroutine!= null){
            StopCoroutine(_repairCoroutine);
        }
    }
    // 시간에 따라 내구도를 0 쪽으로 감소시킨다. 발전기는 이 메서드를 확장해 고장 시 정지한다.
    protected virtual void ApplyWear(){
        _durability = Mathf.Lerp(_durability, 0.0f, Time.deltaTime * 0.002f);
        if(_durability <= 0f){
            _durability = 0f;
        }
    }

    // 매 프레임 기본 마모를 적용한다. 자식이 Update를 재정의하면 호출 여부를 직접 결정한다.
    protected virtual void Update(){
        ApplyWear();
    }
}
