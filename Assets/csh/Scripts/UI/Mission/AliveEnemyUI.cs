using TMPro;
using UnityEngine;

public sealed class AliveEnemyUI : MissionHUDView
{
    // Assign the SAME spawner used by GameManager. Required for initial snapshot.
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private TMP_Text aliveText;
    protected override void Subscribe(GameManager source)
    {
        source.onAliveChanged?.AddListener(Render);
        source.onStateChanged?.AddListener(OnStateChanged);
    }
    protected override void Unsubscribe(GameManager source)
    {
        source.onAliveChanged?.RemoveListener(Render);
        source.onStateChanged?.RemoveListener(OnStateChanged);
    }
    protected override void Refresh(GameManager source) => ReadSpawner();
    private void OnStateChanged(GameManager.MissionState _) => ReadSpawner();
    private void ReadSpawner()
    {
        if (spawner != null) Render(spawner.AliveCount);
        else if (aliveText != null) aliveText.text = "ENEMIES --";
    }
    private void Render(int count)
    {
        if (aliveText != null) aliveText.SetText("ENEMIES {0:0}", (float)count);
    }
}
