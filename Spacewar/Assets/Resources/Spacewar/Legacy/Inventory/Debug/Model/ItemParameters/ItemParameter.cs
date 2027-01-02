using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PlayerInven.Model{
    [CreateAssetMenu]
    // Legacy 아이템의 내구도 등 개별 매개변수 종류를 나타내는 에셋입니다.
    // ItemParam은 이 에셋 참조와 실제 수치를 짝으로 보관합니다.
    public class ItemParameter : ScriptableObject{
        [SerializeField]
        // 아이템 상세 설명에 표시할 매개변수 이름입니다.
        private string _paramName;

        public string ParamName{
            get => _paramName;
            set => _paramName = value;
        }
    }
}

