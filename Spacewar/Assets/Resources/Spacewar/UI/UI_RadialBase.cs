using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 부하계·온도계의 부모. 입력값을 바늘 각도로 변환하고 회전 코루틴을 관리한다.
public class UI_RadialBase : MonoBehaviour{

    [SerializeField]
    // 회전시킬 바늘 오브젝트. 인스펙터에서 연결한다.
    protected GameObject _arrowUI;

    [SerializeField]
    [Range(0, 180)]
    // 설정용 최소 회전값. 현재 UpdateRotation은 아래의 고정 각도를 사용한다.
    protected float _minimumRotation = 0f;

    [SerializeField]
    [Range(0, -230)]
    // 설정용 최대 회전값. 현재 UpdateRotation은 아래의 고정 각도를 사용한다.
    protected float _maximumRotation = -230f;

    [SerializeField]
    protected float _rotationAngle;
    protected Coroutine _playingCoroutine;


    // PowerGenerator에서 받을 값이 0~1 (백분율)일 때의 허용 오차
    [SerializeField]
    [Range(0f, 1f)]
    protected float _percentageTolerance = 0.01f;

    // 두 실수의 차이가 지정한 허용 오차 안인지 검사하는 보조 함수.
    protected static bool IsApproximatelyEqual(float a, float b, float tolerance){
        float difference = Mathf.Abs(a - b);
        return difference <= tolerance;
    }

    // 두 회전의 각도 차이를 기준으로 코루틴 종료 여부를 판단한다.
    protected static bool AreQuaternionsApproximatelyEqual(Quaternion quat1, Quaternion quat2, float maxAngleDifference){
        float angleDifference = Quaternion.Angle(quat1, quat2);
        return angleDifference <= maxAngleDifference;
    }

    // Slerp을 이용한 회전 함수
    // 시작할 때 읽은 회전에서 목표 회전 쪽으로 보간한다. 현재 반복문은 기준 회전을 다시 읽지 않는다.
    IEnumerator SlerpCoroutine(Quaternion targetRotation, float updateSpeed){
        Quaternion currentRotation = _arrowUI.gameObject.transform.rotation;
        while (!AreQuaternionsApproximatelyEqual(currentRotation, targetRotation, 0.1f)){
            Quaternion newRotation = Quaternion.Slerp(currentRotation, targetRotation, updateSpeed * Time.deltaTime);
            _arrowUI.gameObject.transform.rotation = newRotation;
            yield return null;
        }
        _arrowUI.gameObject.transform.rotation = targetRotation;
    }

    // 이전 회전 코루틴을 중단하고 새 목표 회전에 대한 코루틴을 시작한다.
    public void RotateUsingSlerp(Quaternion targetRotation, float updateSpeed){
        if (_playingCoroutine != null)
        {
            StopCoroutine(_playingCoroutine);
        }
        _playingCoroutine = StartCoroutine(SlerpCoroutine(targetRotation, updateSpeed));
    }

    // 백분율에 맞춰서 스프라이트 회전값을 설정하는 함수
    // halfDivided가 true이면 0~-230도 구간, false이면 100% 기준으로 나뉜 두 구간에 값을 대응시킨다.
    public void UpdateRotation(float percentage, float minValue, float maxValue, bool halfDivided){
        if(halfDivided){
            percentage = Mathf.Clamp(percentage, minValue, maxValue);

            float targetAngle = 0f;

            float normalizedPercentage = percentage / 100f; // 0 ~ 1로 정규화
            targetAngle = Mathf.Lerp(0f, -230f, normalizedPercentage);


            // 현재 회전을 Quaternion으로 변환하여 타겟 회전값을 생성
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

            // Slerp을 이용하여 부드럽게 회전
            RotateUsingSlerp(targetRotation, 1f);
        }
        else{
            // 백분율 값이 minValue와 maxValue 사이로 들어온다고 가정
            percentage = Mathf.Clamp(percentage, minValue, maxValue);

            float targetAngle = 0f;

            if (percentage <= 100f){
                // 0% ~ 100% 구간: 0도에서 -190도까지 선형적으로 보간
                float normalizedPercentage = percentage / 100f; // 0 ~ 1로 정규화
                targetAngle = Mathf.Lerp(0f, -190f, normalizedPercentage);
            }
            else{
                // 100% ~ 120% 구간: -191도에서 -230도까지 선형적으로 보간
                float normalizedPercentage = (percentage - 100f) / 20f; // 100 ~ 120% 사이를 0 ~ 1로 정규화
                targetAngle = Mathf.Lerp(-191f, -230f, normalizedPercentage);
            }

            // 현재 회전을 Quaternion으로 변환하여 타겟 회전값을 생성
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

            // Slerp을 이용하여 부드럽게 회전
            RotateUsingSlerp(targetRotation, 1f);
        }
    }

    // 부모는 프레임별 데이터를 읽지 않는다. 자식 부하계·온도계가 UpdateRotation을 호출한다.
    protected virtual void Update(){
    }
}
