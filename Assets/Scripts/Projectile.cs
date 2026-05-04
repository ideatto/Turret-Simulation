using UnityEngine;

/// <summary>
/// 발사체 동작 담당.
/// 생성 시 지정된 방향으로 이동하고, 일정 시간 후 자동 파괴된다.
/// 발사체 프리팹에 부착한다.
/// </summary>
public class Projectile : MonoBehaviour
{
    [Header("이동 설정")]
    [Tooltip("이동 속도 (유닛/초)")]
    [SerializeField] private float speed = 12f;

    [Header("수명")]
    [Tooltip("생성 후 자동 파괴까지의 시간 (초)")]
    [SerializeField] private float lifeTime = 3f;

    private void Start()
    {
        // 일정 시간 후 자기 자신을 파괴 예약
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // 자기 자신의 forward 방향으로 이동
        // 발사 시점에 transform.rotation을 설정해줄 것이므로
        // forward는 발사 방향과 일치함
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}