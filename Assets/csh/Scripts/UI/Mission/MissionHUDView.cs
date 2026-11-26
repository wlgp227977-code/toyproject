using UnityEngine;

// Shared lifecycle only: each derived view owns its presentation.
public abstract class MissionHUDView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    private GameManager bound;

    protected virtual void OnEnable() => Bind();
    protected virtual void Start() => Bind();
    protected virtual void OnDisable() => Unbind();

    private void Bind()
    {
        GameManager source = gameManager != null ? gameManager : GameManager.Instance;
        if (source == null) return;
        if (bound != source)
        {
            Unbind();
            bound = source;
            Subscribe(bound);
        }
        Refresh(bound);
    }

    private void Unbind()
    {
        if (bound != null) Unsubscribe(bound);
        bound = null;
    }

    protected abstract void Subscribe(GameManager source);
    protected abstract void Unsubscribe(GameManager source);
    protected abstract void Refresh(GameManager source);
}
