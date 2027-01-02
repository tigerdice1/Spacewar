using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// UI_FuelBar가 상속하는 진행 막대 표시의 부모. 자식 Transform의 크기로 비율을 표시한다.
public class UI_ProgressBarBase : MonoBehaviour
{

        // 진행률 (0.0f ~ 1.0f 사이의 값)
    [Range(0f, 1f)]
    public float progress = 0f;

    [SerializeField]
    // 실제 크기를 바꿀 막대. Awake에서 첫 번째 자식 Transform으로 지정한다.
    protected Transform _progressBar;

    protected Coroutine _playingCoroutine;

    // 외부 진행률 값을 0~1로 제한해 저장한다. 이 메서드만으로 막대 크기를 갱신하지는 않는다.
    public void SetProgress(float value){
        // 입력값을 0과 1 사이로 제한
        progress = Mathf.Clamp01(value);
    }

    // 진행 막대 공통 초기화를 위한 확장 지점이며 현재 구현은 비어 있다.
    protected void Initialize(){
    }
    // 목표 비율을 막대의 Y 크기에 적용한다. 이 경로에서는 targetPercent 자체를 Clamp하지 않는다.
    // 현재 보간 조건은 X 크기를 비교하므로 X가 같은 목표를 만드는 이 구현에서는 크기가 즉시 적용된다.
    protected void SyncProgressBar(float targetPercent, float updateSpeed, bool useSlerp){
        Vector3 currentScale = _progressBar.localScale;
        Vector3 targetScale = new Vector3(currentScale.x, targetPercent, currentScale.z);
        if(!Mathf.Approximately(targetScale.x, currentScale.x)){
            if(useSlerp){
                _progressBar.localScale = Vector3.Slerp(currentScale, targetScale, Time.deltaTime * updateSpeed);
            }
            else{
                _progressBar.localScale = Vector3.Lerp(currentScale, targetScale, Time.deltaTime * updateSpeed);
            }
        }
        else{
            _progressBar.localScale = targetScale;
        }
    }
    // 표시용 막대로 사용할 첫 번째 자식을 캐시한다.
    protected virtual void Awake(){
        _progressBar = transform.GetChild(0);
    }
    // 진행 막대의 초기화 지점을 호출한다.
    protected virtual void Start(){
        Initialize();
    }

     // 기본 갱신은 비어 있다. UI_FuelBar 같은 자식이 데이터를 읽어 SyncProgressBar를 호출한다.
     protected virtual void Update(){
        
    }
}
