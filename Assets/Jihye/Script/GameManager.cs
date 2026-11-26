using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum MissionState { Briefing, Capture, Extract, Success, Failed }

    [Header("참조")]
    [SerializeField] EnemySpawner spawner;
    [SerializeField] MissionZone captureZone;
    [SerializeField] MissionZone extractZone;
    [SerializeField] GameObject extractMarker;        // 탈출 위치 표시 (처음엔 숨김)

    [Header("미션 시작")]
    [SerializeField] bool startMissionOnPlay;

    [Header("점령")]
    [SerializeField] float captureDuration = 24f;

    [Header("웨이브")]
    [SerializeField] int totalWaves = 5;
    [SerializeField] int firstWaveCount = 4;          // 1웨이브 수 (이후 ×1.5)
    [SerializeField] float countMultiplier = 1.5f;
    [SerializeField] float nextWaveDelay = 2f;        // 웨이브 클리어 후 다음 웨이브까지 대기

    [Header("종료")]
    [SerializeField] bool freezeTimeOnEnd = true;

    [Header("이벤트 (UI 연결용)")]
    public UnityEvent<MissionState> onStateChanged;
    public UnityEvent<float> onCaptureProgress;       // 0~1
    public UnityEvent<int, int> onWaveChanged;        // (현재 웨이브, 총 웨이브)
    public UnityEvent<int> onAliveChanged;
    public UnityEvent onMissionSuccess;
    public UnityEvent onMissionFailed;

    public MissionState State { get; private set; } = MissionState.Briefing;
    public float CaptureProgress => Mathf.Clamp01(captureElapsed / captureDuration);
    public int WaveIndex { get; private set; }
    public int TotalWaves => totalWaves;

    float captureElapsed;
    bool captureDone;
    bool wavesStarted;
    bool nextWavePending;
    MissionZoneVisual captureVisual;

    void Awake() => Instance = this;

    void Start()
    {
        if (extractMarker) extractMarker.SetActive(false);
        if (extractZone) extractZone.gameObject.SetActive(false);

        captureVisual = captureZone.GetComponent<MissionZoneVisual>();   // 없으면 null

        captureZone.OnPlayerInsideChanged += OnCaptureInside;
        extractZone.OnPlayerInsideChanged += OnExtractInside;
        spawner.OnAliveChanged += OnAliveChanged;

        SetState(MissionState.Briefing);

        if (startMissionOnPlay)
            StartMission();
    }

    void OnDestroy()
    {
        if (captureZone) captureZone.OnPlayerInsideChanged -= OnCaptureInside;
        if (extractZone) extractZone.OnPlayerInsideChanged -= OnExtractInside;
        if (spawner) spawner.OnAliveChanged -= OnAliveChanged;
        if (Instance == this) Instance = null;
    }

    // ===== 외부 호출 =====

    // 브리핑 패널 START 버튼
    public void StartMission()
    {
        if (State != MissionState.Briefing) return;

        spawner.SpawnInitial();               // 각 포인트에서 동시 스폰
        SetState(MissionState.Capture);
        onWaveChanged?.Invoke(0, totalWaves);
        Debug.Log($"[GameManager] 미션 시작. 초기 좀비 {spawner.AliveCount}마리 생성.", this);
    }

    // 플레이어 사망 시 호출
    public void OnPlayerDied()
    {
        if (State == MissionState.Success || State == MissionState.Failed)
        {
            Debug.Log($"[GameManager] 플레이어 사망 처리 건너뜀. 현재 상태 {State}.", this);
            return;
        }

        EndMission(false);
        Debug.Log("[GameManager] 플레이어 사망. 미션 실패.", this);
    }

    // ===== 점령 =====

    void Update()
    {
        if (State != MissionState.Capture || captureDone) return;

        // 점령지 안일 때만 증가. 밖에서는 정지 (감소 없음)
        if (!captureZone.PlayerInside) return;

        captureElapsed += Time.deltaTime;
        onCaptureProgress?.Invoke(CaptureProgress);

        if (captureElapsed >= captureDuration)
            CompleteCapture();
    }

    void CompleteCapture()
    {
        if (State != MissionState.Capture || captureDone)
        {
            Debug.Log($"[GameManager] 점령 완료 처리 건너뜀. 현재 상태 {State}.", this);
            return;
        }

        captureElapsed = captureDuration;
        captureDone = true;
        onCaptureProgress?.Invoke(1f);

        if (captureVisual != null) captureVisual.SetCaptured();   // 점령지 파란색 고정

        OpenExtract();                                            // 웨이브와 무관하게 탈출만 활성화
        Debug.Log("[GameManager] 점령 완료. 탈출 구역 활성화.", this);
    }

    // 처음 점령지에 들어간 순간 웨이브 시작 (한 번만)
    void OnCaptureInside(bool inside)
    {
        if (!inside || State != MissionState.Capture || wavesStarted) return;

        wavesStarted = true;
        StartNextWave();
    }

    // ===== 웨이브 =====

    void StartNextWave()
    {
        WaveIndex++;
        onWaveChanged?.Invoke(WaveIndex, totalWaves);

        int count = Mathf.RoundToInt(firstWaveCount * Mathf.Pow(countMultiplier, WaveIndex - 1));
        spawner.SpawnRandom(count);           // 4 → 6 → 9 → 14 → 20
    }

    void OnAliveChanged()
    {
        onAliveChanged?.Invoke(spawner.AliveCount);

        if (!wavesStarted || nextWavePending) return;
        if (State != MissionState.Capture && State != MissionState.Extract) return;   // 종료 후에는 중단
        if (spawner.AliveCount > 0) return;
        if (WaveIndex >= totalWaves) return;  // 마지막 웨이브는 더 이상 진행 없음

        StartCoroutine(CoNextWave());
    }

    IEnumerator CoNextWave()
    {
        nextWavePending = true;
        yield return new WaitForSeconds(nextWaveDelay);
        nextWavePending = false;

        if (State == MissionState.Capture || State == MissionState.Extract)
            StartNextWave();
    }

    // ===== 탈출 / 종료 =====

    void OpenExtract()
    {
        if (State != MissionState.Capture) return;

        if (extractMarker) extractMarker.SetActive(true);
        extractZone.gameObject.SetActive(true);
        SetState(MissionState.Extract);
    }

    void OnExtractInside(bool inside)
    {
        if (inside && State == MissionState.Extract) EndMission(true);
    }

    void SetState(MissionState next)
    {
        State = next;
        onStateChanged?.Invoke(next);
    }

    void EndMission(bool success)
    {
        SetState(success ? MissionState.Success : MissionState.Failed);

        spawner.KillAll();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (freezeTimeOnEnd) Time.timeScale = 0f;

        if (success) onMissionSuccess?.Invoke();
        else onMissionFailed?.Invoke();
    }

#if UNITY_EDITOR
    // ===== 개발용 테스트 키 (빌드에는 포함되지 않음) =====
    void LateUpdate()
    {
        if (!startMissionOnPlay)
        {
            // 수동으로 미션을 시작하는 씬의 테스트 키
            if (Input.GetKeyDown(KeyCode.F1)) StartMission();
            if (Input.GetKeyDown(KeyCode.F2)) DebugKillAllEnemies();
            if (Input.GetKeyDown(KeyCode.F3)) CompleteCapture();
            if (Input.GetKeyDown(KeyCode.F4)) OnPlayerDied();
            return;
        }

        if (Input.GetKeyDown(KeyCode.F1)) DebugKillAllEnemies();
        if (Input.GetKeyDown(KeyCode.F2)) CompleteCapture();
        if (Input.GetKeyDown(KeyCode.F3)) OnPlayerDied();
    }

    void DebugKillAllEnemies()
    {
        int previousCount = spawner.AliveCount;
        spawner.KillAll();
        Debug.Log($"[GameManager] 좀비 전멸 처리. 생존 {previousCount} → {spawner.AliveCount}마리.", this);
    }
#endif
}
