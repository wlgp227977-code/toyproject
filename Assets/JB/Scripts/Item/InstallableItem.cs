using UnityEngine;

public class InstallableItem : MonoBehaviour
{
    public bool IsInstalled => gameObject.activeSelf;

    public void Install(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);
    }

    public void Retrieve()
    {
        gameObject.SetActive(false);
    }
}
