using UnityEngine;

/// <summary>
/// 포탑의 회전 + 조준 + 발사 로직.
/// </summary>
public class TurretController : MonoBehaviour
{
    [Header("타겟")]
    [SerializeField] private Transform target;

    [Header("회전 축")]
    [SerializeField] private Transform yawPivot;
    [SerializeField] private Transform pitchPivot;
    [SerializeField] private Transform muzzlePoint;

    [Header("회전 속도")]
    [SerializeField] private float yawSpeed = 90f;
    [SerializeField] private float pitchSpeed = 60f;

    [Header("Pitch 각도 제한")]
    [SerializeField] private float minPitch = -45f;
    [SerializeField] private float maxPitch = 20f;

    [Header("조준 판정")]
    [SerializeField] private float fireAngleThreshold = 5f;

    [Header("발사 설정")]
    [Tooltip("발사할 발사체 프리팹")]
    [SerializeField] private GameObject projectilePrefab;
    [Tooltip("발사 간격 (초)")]
    [SerializeField] private float fireInterval = 0.5f;

    public bool IsAimed { get; private set; }

    // 마지막 발사 시각 (발사 간격 관리용)
    private float lastFireTime = -Mathf.Infinity;

    private void Update()
    {
        if (target == null || yawPivot == null || pitchPivot == null || muzzlePoint == null) return;

        UpdateYaw();
        UpdatePitch();
        UpdateAimCheck();
        TryFire();
    }

    private void UpdateYaw()
    {
        Vector3 toTarget = target.position - yawPivot.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(toTarget, Vector3.up);

        yawPivot.rotation = Quaternion.RotateTowards(
            yawPivot.rotation,
            targetRotation,
            yawSpeed * Time.deltaTime
        );
    }

    private void UpdatePitch()
    {
        Vector3 toTarget = target.position - pitchPivot.position;
        float horizontalDist = new Vector2(toTarget.x, toTarget.z).magnitude;
        float height = toTarget.y;

        float desiredPitch = -Mathf.Atan2(height, horizontalDist) * Mathf.Rad2Deg;
        desiredPitch = Mathf.Clamp(desiredPitch, minPitch, maxPitch);

        Quaternion targetLocalRotation = Quaternion.Euler(desiredPitch, 0f, 0f);

        pitchPivot.localRotation = Quaternion.RotateTowards(
            pitchPivot.localRotation,
            targetLocalRotation,
            pitchSpeed * Time.deltaTime
        );
    }

    private void UpdateAimCheck()
    {
        Vector3 toTarget = target.position - muzzlePoint.position;
        float angle = Vector3.Angle(muzzlePoint.forward, toTarget);
        IsAimed = angle <= fireAngleThreshold;
    }

    /// <summary>
    /// 조준 완료 상태 + 발사 간격 충족 시 발사체 생성.
    /// </summary>
    private void TryFire()
    {
        // 조준 안 됐으면 발사 X
        if (!IsAimed) return;

        // 발사 간격 체크
        if (Time.time - lastFireTime < fireInterval) return;

        // 프리팹 미할당 방어
        if (projectilePrefab == null)
        {
            Debug.LogWarning("Projectile Prefab이 할당되지 않았습니다.");
            return;
        }

        Fire();
        lastFireTime = Time.time;
    }

    /// <summary>
    /// 발사체를 MuzzlePoint 위치 + forward 방향으로 생성한다.
    /// </summary>
    private void Fire()
    {
        // 위치: MuzzlePoint.position
        // 회전: MuzzlePoint.rotation (이러면 발사체의 forward = MuzzlePoint.forward)
        Instantiate(projectilePrefab, muzzlePoint.position, muzzlePoint.rotation);
    }

    // ───── 디버깅 도우미 ─────
    private void OnDrawGizmos()
    {
        if (muzzlePoint == null || target == null) return;

        Gizmos.color = IsAimed ? Color.green : Color.red;
        Gizmos.DrawLine(muzzlePoint.position, muzzlePoint.position + muzzlePoint.forward * 10f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(muzzlePoint.position, target.position);
    }
}