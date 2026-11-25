using UnityEngine;

public class InstallableItem : MonoBehaviour, IRetrievable
{
    public bool IsInstalled => gameObject.activeSelf;

    public virtual bool CanRetrieve => IsInstalled;

    public virtual void Install(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);
    }

    public virtual void Retrieve()
    {
        gameObject.SetActive(false);
    }
}
