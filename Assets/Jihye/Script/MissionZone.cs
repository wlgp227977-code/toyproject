using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MissionZone : MonoBehaviour
{
    public bool PlayerInside => insideCount > 0;
    public event Action<bool> OnPlayerInsideChanged;

    int insideCount;   // 플레이어 콜라이더가 여러 개여도 안전하게 처리

    void Reset() => GetComponent<Collider>().isTrigger = true;

    static bool IsPlayer(Collider c)
    {
        if (c.CompareTag("Player")) return true;
        var rb = c.attachedRigidbody;
        return rb != null && rb.CompareTag("Player");
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        if (insideCount++ == 0) OnPlayerInsideChanged?.Invoke(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other)) return;
        if (--insideCount <= 0)
        {
            insideCount = 0;
            OnPlayerInsideChanged?.Invoke(false);
        }
    }

    // 존이 꺼졌다 켜질 때 상태 초기화
    void OnDisable()
    {
        if (insideCount > 0) { insideCount = 0; OnPlayerInsideChanged?.Invoke(false); }
    }
}