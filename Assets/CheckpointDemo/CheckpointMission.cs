using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace ZeroCola.Checkpoint
{
    public sealed class CheckpointMission : MonoBehaviour
    {
        [SerializeField] private Transform mapGeometry, insertion, relay;
        [SerializeField] private Transform[] sentryPosts, waveDoors;
        [SerializeField] private Enemy[] archetypes;
        [SerializeField] private CheckpointMarine playerPrefab;
        [SerializeField] private GameObject riflePrefab;
        [SerializeField] private ImpactGrenade grenadePrefab;
        [SerializeField] private Material rifleMaterial;
        public const float CaptureSeconds = RelayObjective.Duration, CaptureRadius = 4.5f, ExtractRadius = 3f;
        private RelayObjective objective = new RelayObjective();
        public MissionPhase Phase => objective.Phase;
        public float Progress => objective.Seconds;
        public int Wave => objective.Wave;
        public int Kills { get; private set; }
        public int Alive => guards.Count;
        public bool InZone { get; private set; }
        public CheckpointMarine Marine { get; private set; }
        public bool Playing => objective.Playing;
        public Vector3 Goal => Phase == MissionPhase.Extract ? insertion.position : relay.position;
        public string Error { get; private set; }
        private readonly List<CheckpointGuard> guards = new List<CheckpointGuard>();
        private Transform roster, inactive;
        private void Start()
        {
            // Older copies of the demo scene already exist in team worktrees.
            if (!playerPrefab)
            {
                var asset = Resources.Load<GameObject>("Checkpoint/CheckpointPlayer");
                if (asset) asset.TryGetComponent(out playerPrefab);
            }
            if (!playerPrefab) { FailSetup("CheckpointPlayer 프리팹을 찾지 못했습니다."); return; }
            if (!mapGeometry || !insertion || !relay || !riflePrefab || !grenadePrefab ||
                archetypes == null || archetypes.Length != 3 || sentryPosts == null || sentryPosts.Length < 2 ||
                waveDoors == null || waveDoors.Length < 3)
            { FailSetup("씬의 미션 마커 또는 기존 에셋 참조를 확인하세요."); return; }
            foreach (var e in archetypes)
                if (!e || !e.enemyData) { FailSetup("적 프리팹 또는 EnemyData가 누락됐습니다."); return; }
            var surface = mapGeometry.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            Physics.SyncTransforms();
            surface.BuildNavMesh();
            if (!Reachable(insertion, relay)) { FailSetup("시작점과 점령지를 잇는 경로가 없습니다."); return; }
            foreach (var p in sentryPosts)
                if (!Reachable(p, relay)) { FailSetup("초기 적 위치에 경로가 없습니다."); return; }
            foreach (var p in waveDoors)
                if (!Reachable(p, relay)) { FailSetup("증원 지점에 경로가 없습니다."); return; }
            inactive = new GameObject("Inactive prefab staging").transform;
            inactive.SetParent(transform, false);
            inactive.gameObject.SetActive(false);
            CreateRound();
        }
        private static bool Reachable(Transform a, Transform b)
        {
            if (!a || !b || !NavMesh.SamplePosition(a.position, out var from, 1.5f, NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(b.position, out var to, 1.5f, NavMesh.AllAreas)) return false;
            var path = new NavMeshPath();
            return NavMesh.CalculatePath(from.position, to.position, NavMesh.AllAreas, path) &&
                path.status == NavMeshPathStatus.PathComplete;
        }
        private void FailSetup(string message)
        {
            Error = message; objective.SetupFailed(); Debug.LogError(message, this);
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        }
        private void CreateRound()
        {
            if (roster) { roster.gameObject.SetActive(false); Destroy(roster.gameObject); }
            guards.Clear();
            roster = new GameObject("Round actors").transform;
            roster.SetParent(transform, false);
            Marine = playerPrefab.Spawn(roster, insertion, this, riflePrefab, rifleMaterial, grenadePrefab);
            objective = new RelayObjective(); Kills = 0; InZone = false;
            Marine.SetControl(false);
        }
        public void Deploy()
        {
            if (Phase == MissionPhase.Won || Phase == MissionPhase.Lost)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(0);
                return;
            }

            if (Phase != MissionPhase.Briefing || !Marine) return;

            objective.Start();
            Marine.SetControl(true);

            foreach (var post in sentryPosts)
                Spawn(0, post, false);
        }
        private void Update()
        {
            if (!Playing)
            {
                if (Phase != MissionPhase.SetupError && Input.GetKeyDown(KeyCode.Return)) Deploy();
                return;
            }
            InZone = InRadius(relay.position, CaptureRadius);
            objective.Advance(Time.deltaTime, InZone, SendWave);
            if (objective.CanExtract(Alive, InRadius(insertion.position, ExtractRadius))) End(true);
        }
        private void SendWave(int wave)
        {
            for (int i = 0; i < wave + 1; i++)
                Spawn(wave == 3 && i == 0 ? 2 : (i + wave) % 2, waveDoors[(i + wave - 1) % waveDoors.Length], true);
        }
        private bool InRadius(Vector3 point, float radius)
        {
            Vector3 d = Marine.transform.position - point;
            return Mathf.Abs(d.y) < 2.4f && d.x * d.x + d.z * d.z <= radius * radius;
        }
        private void Spawn(int index, Transform marker, bool alert)
        {
            var source = archetypes[index];
            NavMesh.SamplePosition(marker.position, out var hit, 1.5f, NavMesh.AllAreas);
            var obj = Instantiate(source.gameObject, hit.position + Vector3.up, marker.rotation, inactive);
            obj.GetComponent<Enemy>().enabled = false;
            if (obj.TryGetComponent<VisionSensor>(out var sensor)) sensor.enabled = false;
            if (obj.TryGetComponent<Animator>(out var anim)) anim.enabled = false;
            obj.layer = 11;
            var guard = obj.AddComponent<CheckpointGuard>();
            guard.Initialize(this, source.enemyData, alert);
            guards.Add(guard);
            obj.transform.SetParent(roster, true);
            obj.SetActive(true);
        }
        public void GuardLost(CheckpointGuard guard) { if (guards.Remove(guard)) Kills++; }
        public void Blast(Vector3 point)
        {
            if (!Playing) return;
            Marine.ShowImpact(point);
            for (int i = guards.Count - 1; i >= 0; i--)
            {
                var g = guards[i];
                Vector3 delta = g.transform.position - point;
                if (delta.sqrMagnitude <= 25f && !Physics.Linecast(point + Vector3.up * 0.12f,
                    g.transform.position, 1, QueryTriggerInteraction.Ignore))
                    g.OnDamage(180f, point, Vector3.up);
            }
        }
        public Vector3 GetObjectiveForHUD()
        {
            if (Phase == MissionPhase.Clear && guards.Count > 0)
            {
                var nearest = guards[0];
                foreach (var g in guards)
                    if ((g.transform.position-Marine.transform.position).sqrMagnitude <
                        (nearest.transform.position-Marine.transform.position).sqrMagnitude) nearest = g;
                return nearest.transform.position;
            }
            return Goal + Vector3.up;
        }
        public void End(bool won)
        {
            if (!Playing) return;
            objective.End(won);
            Marine.SetControl(false);
            foreach (var g in guards) g.Halt();
        }
        private void OnDestroy() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }
}
