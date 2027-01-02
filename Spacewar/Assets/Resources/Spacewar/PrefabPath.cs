using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Resources.Load에 넘기는 공용 프리팹 경로 문자열을 모은다. 경로는 Resources 폴더 기준이며 확장자를 제외한다.
public class PrefabPath : MonoBehaviour
{
    // 투사체 및 도구 프리팹 경로이다. ItemManager는 도구 두 경로를 아이템 ID 조회 목록에 등록한다.
    public static string BulletPrefabPath = "Spacewar/Projectiles/BULLET";
    public static string WrenchPrefabPath = "Spacewar/Item/Tool_Wrench/Tool_Wrench";
    public static string DriverPrefabPath = "Spacewar/Item/Tool_Driver/Tool_Driver";
    // 기존 플레이어 리소스 경로이다. 현재 GameManager 스폰은 이 문자열 대신 씬에 연결된 프리팹 필드를 사용한다.
    public static string PlayerModelPrefabPath = "Spacewar/Player/DefaultPlayerModel";
    public static string PlayerControllerPrefabPath = "Spacewar/Player/PlayerController";
    public static string PlayerUIPrefabPath = "Spacewar/Player/Personal_UI";

}
