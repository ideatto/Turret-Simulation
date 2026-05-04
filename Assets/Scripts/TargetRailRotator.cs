using UnityEngine;

/// <summary>
/// TargetRailPivot에 부착하여 자식(TargetDrone)을 원형 경로로 이동시킨다.
/// 자기 자신을 Y축으로 회전시키면, 자식 오브젝트가 자동으로 원을 그리며 이동한다.
/// </summary>
public class TargetRailRotator : MonoBehaviour
{
    [Header("이동 설정")]
    [Tooltip("드론의 회전 속도 (도/초). 양수: 시계반대방향, 음수: 시계방향")]
    [SerializeField] private float rotateSpeed = 30f;

    private void Update()
    {
        // Y축(World Up) 기준으로 매 프레임 회전
        // Time.deltaTime을 곱해 프레임레이트와 무관하게 일정 속도 유지
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }
}